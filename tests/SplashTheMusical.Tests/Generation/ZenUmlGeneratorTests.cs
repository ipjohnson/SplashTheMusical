using CsCheck;
using SplashTheMusical.Diagrams.ZenUml;

namespace SplashTheMusical.Tests.Generation;

/// <summary>The documents of <see cref="ZenUmlGenerator"/> reach every declaration, statement, fragment and form.</summary>
public class ZenUmlGeneratorTests
{
	[VerifyTest]
	public void ReachesEveryDeclarationStatementFragmentAndForm()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		ZenUmlGenerator.Document.Sample(document =>
		{
			lock (seen)
			{
				if (document.DiagramTitle is not null)
				{
					seen.Add("title");
				}

				if (document.Starter is { } starter)
				{
					seen.Add(starter.Name is null ? "starter without name" : "starter");
				}

				foreach (var declaration in document.Declarations)
				{
					if (declaration is ZenUmlGroup group)
					{
						seen.Add(group.Participants is null ? "group without braces" : "group");
					}
					else
					{
						Participant((ZenUmlParticipant)declaration);
					}
				}

				Walk(document.Statements);
			}

			void Participant(ZenUmlParticipant participant)
			{
				seen.Add("participant");
				if (participant.Type is not null)
				{
					seen.Add("type");
				}

				if (participant.Stereotype is not null)
				{
					seen.Add("stereotype");
				}

				if (participant.Emoji is not null)
				{
					seen.Add("emoji");
				}

				if (participant.Width is not null)
				{
					seen.Add("width");
				}

				if (participant.Label is not null)
				{
					seen.Add("label");
				}

				if (participant.Color is not null)
				{
					seen.Add("color");
				}

				if (!ZenUmlLexer.IsBareName(participant.Name))
				{
					seen.Add("quoted name");
				}
			}

			void Walk(List<ZenUmlStatement>? statements)
			{
				foreach (var statement in statements ?? [])
				{
					seen.Add(statement.GetType().Name);
					if (statement.Comment is not null)
					{
						seen.Add("comment");
					}

					switch (statement)
					{
						case ZenUmlMessage message:
							seen.Add(message.To is null ? "message without receiver" : message.From is null ? "message with receiver" : "message with sender");
							if (message.Assignment is { } assignment)
							{
								seen.Add(assignment.Type is null ? "assignment" : "typed assignment");
							}

							if (message.Statements is not null)
							{
								seen.Add("message block");
							}

							Walk(message.Statements);
							break;
						case ZenUmlAsyncMessage async:
							seen.Add(async.Reply ? "reply" : async.From is null ? "async to receiver" : async.Content is null ? "async without colon" : "async");
							break;
						case ZenUmlCreation creation:
							seen.Add(creation.Constructor is null ? "new alone" : creation.Parameters is null ? "new without parameters" : "new with parameters");
							Walk(creation.Statements);
							break;
						case ZenUmlFragment fragment:
							seen.Add(fragment.Kind.ToString());
							Walk(fragment.Statements);
							break;
						case ZenUmlAlt alt:
							seen.Add(alt.ElseIfs.Count > 0 ? "else if" : "if");
							if (alt.Else is not null)
							{
								seen.Add("else");
							}

							Walk(alt.Statements);
							foreach (var branch in alt.ElseIfs)
							{
								Walk(branch.Statements);
							}

							Walk(alt.Else?.Statements);
							break;
						case ZenUmlTry @try:
							seen.Add(@try.Catches.Count > 0 ? "catch" : "try");
							if (@try.Finally is not null)
							{
								seen.Add("finally");
							}

							Walk(@try.Statements);
							break;
					}
				}
			}
		});

		string[] expected =
		[
			"title", "starter", "starter without name", "group", "group without braces", "participant", "type", "stereotype",
			"emoji", "width", "label", "color", "quoted name", "comment", nameof(ZenUmlMessage), nameof(ZenUmlAsyncMessage),
			nameof(ZenUmlReturnMessage), nameof(ZenUmlReturn), nameof(ZenUmlCreation), nameof(ZenUmlDivider), nameof(ZenUmlRef),
			nameof(ZenUmlFragment), nameof(ZenUmlAlt), nameof(ZenUmlTry), "message without receiver", "message with receiver",
			"message with sender", "assignment", "typed assignment", "message block", "reply", "async to receiver",
			"async without colon", "async", "new alone", "new without parameters", "new with parameters", "if", "else if",
			"else", "try", "catch", "finally", .. Enum.GetNames<ZenUmlFragmentKind>(),
		];
		expected.Except(seen).Should().BeEmpty();
	}
}

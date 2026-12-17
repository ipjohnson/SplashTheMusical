package stm;

import stm.dreadprobe.DreadProbe;

public final class Main {
	public static void main(String[] args) {
		for (String line : DreadProbe.lines()) {
			System.out.println(line);
		}
	}
}

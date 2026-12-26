package stm;

import stm.peleprobe.PeleProbe;

public final class Main {
	public static void main(String[] args) {
		for (String line : PeleProbe.lines()) {
			System.out.println(line);
		}
	}
}

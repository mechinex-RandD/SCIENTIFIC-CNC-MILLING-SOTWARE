using System;
using System.ComponentModel;

namespace HSMAdvisor.Interfaces
{
	// Token: 0x0200018B RID: 395
	[LicenseProvider(typeof(Class41))]
	public interface GInterface2
	{
		// Token: 0x1700030C RID: 780
		// (get) Token: 0x060011E8 RID: 4584
		// (set) Token: 0x060011E9 RID: 4585
		double Diameter { get; set; }

		// Token: 0x1700030D RID: 781
		// (get) Token: 0x060011EA RID: 4586
		// (set) Token: 0x060011EB RID: 4587
		bool Diameter_m { get; set; }

		// Token: 0x1700030E RID: 782
		// (get) Token: 0x060011EC RID: 4588
		// (set) Token: 0x060011ED RID: 4589
		double Effective_Dia { get; set; }

		// Token: 0x1700030F RID: 783
		// (get) Token: 0x060011EE RID: 4590
		// (set) Token: 0x060011EF RID: 4591
		bool Effective_Dia_m { get; set; }

		// Token: 0x17000310 RID: 784
		// (get) Token: 0x060011F0 RID: 4592
		// (set) Token: 0x060011F1 RID: 4593
		int Flute_N { get; set; }

		// Token: 0x17000311 RID: 785
		// (get) Token: 0x060011F2 RID: 4594
		// (set) Token: 0x060011F3 RID: 4595
		double Flute_Len { get; set; }

		// Token: 0x17000312 RID: 786
		// (get) Token: 0x060011F4 RID: 4596
		// (set) Token: 0x060011F5 RID: 4597
		bool Flute_Len_m { get; set; }

		// Token: 0x17000313 RID: 787
		// (get) Token: 0x060011F6 RID: 4598
		// (set) Token: 0x060011F7 RID: 4599
		double Ideal_Flute_Len { get; set; }

		// Token: 0x17000314 RID: 788
		// (get) Token: 0x060011F8 RID: 4600
		// (set) Token: 0x060011F9 RID: 4601
		double Stickout { get; set; }

		// Token: 0x17000315 RID: 789
		// (get) Token: 0x060011FA RID: 4602
		// (set) Token: 0x060011FB RID: 4603
		bool Stickout_m { get; set; }

		// Token: 0x17000316 RID: 790
		// (get) Token: 0x060011FC RID: 4604
		// (set) Token: 0x060011FD RID: 4605
		double Ideal_Len { get; set; }

		// Token: 0x17000317 RID: 791
		// (get) Token: 0x060011FE RID: 4606
		// (set) Token: 0x060011FF RID: 4607
		double Helix { get; set; }

		// Token: 0x17000318 RID: 792
		// (get) Token: 0x06001200 RID: 4608
		// (set) Token: 0x06001201 RID: 4609
		double LeadAngle { get; set; }

		// Token: 0x17000319 RID: 793
		// (get) Token: 0x06001202 RID: 4610
		// (set) Token: 0x06001203 RID: 4611
		double Corner_Rad { get; set; }

		// Token: 0x1700031A RID: 794
		// (get) Token: 0x06001204 RID: 4612
		// (set) Token: 0x06001205 RID: 4613
		bool Corner_Rad_m { get; set; }

		// Token: 0x1700031B RID: 795
		// (get) Token: 0x06001206 RID: 4614
		// (set) Token: 0x06001207 RID: 4615
		double Shank_Dia { get; set; }

		// Token: 0x1700031C RID: 796
		// (get) Token: 0x06001208 RID: 4616
		// (set) Token: 0x06001209 RID: 4617
		bool Shank_Dia_m { get; set; }

		// Token: 0x1700031D RID: 797
		// (get) Token: 0x0600120A RID: 4618
		// (set) Token: 0x0600120B RID: 4619
		double Shoulder_Len { get; set; }

		// Token: 0x1700031E RID: 798
		// (get) Token: 0x0600120C RID: 4620
		// (set) Token: 0x0600120D RID: 4621
		bool Shoulder_Len_m { get; set; }

		// Token: 0x1700031F RID: 799
		// (get) Token: 0x0600120E RID: 4622
		// (set) Token: 0x0600120F RID: 4623
		double Shoulder_Dia { get; set; }

		// Token: 0x17000320 RID: 800
		// (get) Token: 0x06001210 RID: 4624
		// (set) Token: 0x06001211 RID: 4625
		bool Shoulder_Dia_m { get; set; }

		// Token: 0x17000321 RID: 801
		// (get) Token: 0x06001212 RID: 4626
		// (set) Token: 0x06001213 RID: 4627
		bool Shoulder_Tapered { get; set; }

		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06001214 RID: 4628
		// (set) Token: 0x06001215 RID: 4629
		double WOC { get; set; }

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06001216 RID: 4630
		// (set) Token: 0x06001217 RID: 4631
		bool WOC_m { get; set; }

		// Token: 0x17000324 RID: 804
		// (get) Token: 0x06001218 RID: 4632
		// (set) Token: 0x06001219 RID: 4633
		double WOC_PC { get; set; }

		// Token: 0x17000325 RID: 805
		// (get) Token: 0x0600121A RID: 4634
		// (set) Token: 0x0600121B RID: 4635
		double WOC_DEG { get; set; }

		// Token: 0x17000326 RID: 806
		// (get) Token: 0x0600121C RID: 4636
		// (set) Token: 0x0600121D RID: 4637
		double DOC { get; set; }

		// Token: 0x17000327 RID: 807
		// (get) Token: 0x0600121E RID: 4638
		// (set) Token: 0x0600121F RID: 4639
		bool DOC_m { get; set; }

		// Token: 0x17000328 RID: 808
		// (get) Token: 0x06001220 RID: 4640
		// (set) Token: 0x06001221 RID: 4641
		double DOC_PC { get; set; }

		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06001222 RID: 4642
		// (set) Token: 0x06001223 RID: 4643
		bool Slotting { get; set; }

		// Token: 0x1700032A RID: 810
		// (get) Token: 0x06001224 RID: 4644
		// (set) Token: 0x06001225 RID: 4645
		double Ideal_DOC { get; set; }

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x06001226 RID: 4646
		// (set) Token: 0x06001227 RID: 4647
		double Ideal_WOC { get; set; }

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x06001228 RID: 4648
		// (set) Token: 0x06001229 RID: 4649
		double Ideal_Slot_DOC { get; set; }

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x0600122A RID: 4650
		// (set) Token: 0x0600122B RID: 4651
		double Ideal_Side_DOC { get; set; }

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600122C RID: 4652
		// (set) Token: 0x0600122D RID: 4653
		double Ideal_Side_WOC { get; set; }

		// Token: 0x1700032F RID: 815
		// (get) Token: 0x0600122E RID: 4654
		// (set) Token: 0x0600122F RID: 4655
		double StepOver { get; set; }

		// Token: 0x17000330 RID: 816
		// (get) Token: 0x06001230 RID: 4656
		// (set) Token: 0x06001231 RID: 4657
		bool StepOver_m { get; set; }

		// Token: 0x17000331 RID: 817
		// (get) Token: 0x06001232 RID: 4658
		// (set) Token: 0x06001233 RID: 4659
		double StepOver_Angle { get; set; }

		// Token: 0x17000332 RID: 818
		// (get) Token: 0x06001234 RID: 4660
		// (set) Token: 0x06001235 RID: 4661
		double Ramp { get; set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x06001236 RID: 4662
		// (set) Token: 0x06001237 RID: 4663
		bool RampMilling { get; set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x06001238 RID: 4664
		// (set) Token: 0x06001239 RID: 4665
		double Ramp_Factor { get; set; }

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x0600123A RID: 4666
		// (set) Token: 0x0600123B RID: 4667
		bool Circle_Comp { get; set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x0600123C RID: 4668
		// (set) Token: 0x0600123D RID: 4669
		double Circle_Comp_Factor { get; set; }

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x0600123E RID: 4670
		// (set) Token: 0x0600123F RID: 4671
		double Circle_Dia { get; set; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x06001240 RID: 4672
		// (set) Token: 0x06001241 RID: 4673
		bool Circle_Dia_m { get; set; }

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06001242 RID: 4674
		// (set) Token: 0x06001243 RID: 4675
		int Circle_External { get; set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06001244 RID: 4676
		// (set) Token: 0x06001245 RID: 4677
		double Plunge_Ramp_Pitch { get; set; }

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06001246 RID: 4678
		// (set) Token: 0x06001247 RID: 4679
		int RPM_Plunge { get; set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06001248 RID: 4680
		// (set) Token: 0x06001249 RID: 4681
		bool RPM_Plunge_Lock { get; set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x0600124A RID: 4682
		// (set) Token: 0x0600124B RID: 4683
		double FEED_Plunge { get; set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x0600124C RID: 4684
		// (set) Token: 0x0600124D RID: 4685
		int FEED_Plunge_Mode { get; set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x0600124E RID: 4686
		// (set) Token: 0x0600124F RID: 4687
		bool Chip_Thinning { get; set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x06001250 RID: 4688
		// (set) Token: 0x06001251 RID: 4689
		bool HSM { get; set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06001252 RID: 4690
		// (set) Token: 0x06001253 RID: 4691
		double Chip_Thickness { get; set; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06001254 RID: 4692
		// (set) Token: 0x06001255 RID: 4693
		double _WOC { get; set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06001256 RID: 4694
		// (set) Token: 0x06001257 RID: 4695
		double Thread_Pitch { get; set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06001258 RID: 4696
		// (set) Token: 0x06001259 RID: 4697
		double Pilot_Hole { get; set; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x0600125A RID: 4698
		// (set) Token: 0x0600125B RID: 4699
		double TopFluteDiameter { get; set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x0600125C RID: 4700
		// (set) Token: 0x0600125D RID: 4701
		double max_deflection_PC { get; set; }
	}
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using HSMAdvisorDatabase.MachineDataBase;
using HSMAdvisorDatabase.MainDataBase;
using HSMAdvisorDatabase.ToolDataBase;

namespace HSMAdvisor.Interfaces
{
	// Token: 0x0200018A RID: 394
	[LicenseProvider(typeof(Class41))]
	public interface GInterface1
	{
		// Token: 0x06001185 RID: 4485
		bool Calculate(bool preset_SPEEDS);

		// Token: 0x06001186 RID: 4486
		void SetMaterial(int material_id);

		// Token: 0x06001187 RID: 4487
		void SetToolCoating(Enums.ToolCoatings toolCoating_id);

		// Token: 0x06001188 RID: 4488
		void SetToolMaterial(Enums.ToolMaterials toolMaterial_id);

		// Token: 0x06001189 RID: 4489
		void SetToolType(Enums.ToolTypes toolType_id);

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x0600118A RID: 4490
		Machine Machine { get; }

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x0600118B RID: 4491
		Material Material { get; }

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x0600118C RID: 4492
		ToolType Tool_Type { get; }

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x0600118D RID: 4493
		ToolMaterial Tool_Material { get; }

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x0600118E RID: 4494
		ToolCoating Coating { get; }

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x0600118F RID: 4495
		Tool Tool { get; }

		// Token: 0x170002E0 RID: 736
		// (get) Token: 0x06001190 RID: 4496
		Cut Cut { get; }

		// Token: 0x170002E1 RID: 737
		// (get) Token: 0x06001191 RID: 4497
		// (set) Token: 0x06001192 RID: 4498
		int RPM { get; set; }

		// Token: 0x170002E2 RID: 738
		// (get) Token: 0x06001193 RID: 4499
		// (set) Token: 0x06001194 RID: 4500
		double FEED { get; set; }

		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x06001195 RID: 4501
		// (set) Token: 0x06001196 RID: 4502
		double SFM { get; set; }

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x06001197 RID: 4503
		// (set) Token: 0x06001198 RID: 4504
		double IPT { get; set; }

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06001199 RID: 4505
		// (set) Token: 0x0600119A RID: 4506
		double Real_SFM { get; set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x0600119B RID: 4507
		// (set) Token: 0x0600119C RID: 4508
		double Real_IPT { get; set; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x0600119D RID: 4509
		// (set) Token: 0x0600119E RID: 4510
		double Ideal_SFM { get; set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x0600119F RID: 4511
		// (set) Token: 0x060011A0 RID: 4512
		double Ideal_IPT { get; set; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060011A1 RID: 4513
		// (set) Token: 0x060011A2 RID: 4514
		double Speed_PC { get; set; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060011A3 RID: 4515
		// (set) Token: 0x060011A4 RID: 4516
		double Feed_PC { get; set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060011A5 RID: 4517
		// (set) Token: 0x060011A6 RID: 4518
		int Tool_Max_RPM { get; set; }

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060011A7 RID: 4519
		// (set) Token: 0x060011A8 RID: 4520
		bool Input_Units_m { get; set; }

		// Token: 0x170002ED RID: 749
		// (get) Token: 0x060011A9 RID: 4521
		// (set) Token: 0x060011AA RID: 4522
		bool Result_Units_m { get; set; }

		// Token: 0x170002EE RID: 750
		// (get) Token: 0x060011AB RID: 4523
		// (set) Token: 0x060011AC RID: 4524
		bool SFM_m { get; set; }

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x060011AD RID: 4525
		// (set) Token: 0x060011AE RID: 4526
		bool IPT_m { get; set; }

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x060011AF RID: 4527
		// (set) Token: 0x060011B0 RID: 4528
		bool FEED_m { get; set; }

		// Token: 0x170002F1 RID: 753
		// (get) Token: 0x060011B1 RID: 4529
		// (set) Token: 0x060011B2 RID: 4530
		bool Max_HP_m { get; set; }

		// Token: 0x170002F2 RID: 754
		// (get) Token: 0x060011B3 RID: 4531
		// (set) Token: 0x060011B4 RID: 4532
		bool Max_Torque_m { get; set; }

		// Token: 0x170002F3 RID: 755
		// (get) Token: 0x060011B5 RID: 4533
		// (set) Token: 0x060011B6 RID: 4534
		bool Max_Feed_m { get; set; }

		// Token: 0x170002F4 RID: 756
		// (get) Token: 0x060011B7 RID: 4535
		// (set) Token: 0x060011B8 RID: 4536
		List<Calculation.override_> Override_Arr { get; set; }

		// Token: 0x170002F5 RID: 757
		// (get) Token: 0x060011B9 RID: 4537
		// (set) Token: 0x060011BA RID: 4538
		Calculation.override_ SFM_Override { get; set; }

		// Token: 0x170002F6 RID: 758
		// (get) Token: 0x060011BB RID: 4539
		// (set) Token: 0x060011BC RID: 4540
		Calculation.override_ Feed_Override { get; set; }

		// Token: 0x170002F7 RID: 759
		// (get) Token: 0x060011BD RID: 4541
		Calculation.Gages_ Gages { get; }

		// Token: 0x170002F8 RID: 760
		// (get) Token: 0x060011BE RID: 4542
		// (set) Token: 0x060011BF RID: 4543
		double max_torque_PC { get; set; }

		// Token: 0x170002F9 RID: 761
		// (get) Token: 0x060011C0 RID: 4544
		// (set) Token: 0x060011C1 RID: 4545
		double ProdFactor { get; set; }

		// Token: 0x170002FA RID: 762
		// (get) Token: 0x060011C2 RID: 4546
		// (set) Token: 0x060011C3 RID: 4547
		int Productivity { get; set; }

		// Token: 0x170002FB RID: 763
		// (get) Token: 0x060011C4 RID: 4548
		// (set) Token: 0x060011C5 RID: 4549
		double HSM_SFM_Factor { get; set; }

		// Token: 0x170002FC RID: 764
		// (get) Token: 0x060011C6 RID: 4550
		// (set) Token: 0x060011C7 RID: 4551
		double chip_real_thinning_factor { get; set; }

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x060011C8 RID: 4552
		// (set) Token: 0x060011C9 RID: 4553
		double tool_load_feed_factor { get; set; }

		// Token: 0x170002FE RID: 766
		// (get) Token: 0x060011CA RID: 4554
		// (set) Token: 0x060011CB RID: 4555
		double ccf { get; set; }

		// Token: 0x170002FF RID: 767
		// (get) Token: 0x060011CC RID: 4556
		// (set) Token: 0x060011CD RID: 4557
		int critical_RPM { get; set; }

		// Token: 0x17000300 RID: 768
		// (get) Token: 0x060011CE RID: 4558
		// (set) Token: 0x060011CF RID: 4559
		bool bigLoop { get; set; }

		// Token: 0x17000301 RID: 769
		// (get) Token: 0x060011D0 RID: 4560
		// (set) Token: 0x060011D1 RID: 4561
		double big_loop_cross_override { get; set; }

		// Token: 0x17000302 RID: 770
		// (get) Token: 0x060011D2 RID: 4562
		// (set) Token: 0x060011D3 RID: 4563
		double helix_factor { get; set; }

		// Token: 0x17000303 RID: 771
		// (get) Token: 0x060011D4 RID: 4564
		// (set) Token: 0x060011D5 RID: 4565
		double tool_chipload { get; set; }

		// Token: 0x17000304 RID: 772
		// (get) Token: 0x060011D6 RID: 4566
		// (set) Token: 0x060011D7 RID: 4567
		double tool_05_chipload { get; set; }

		// Token: 0x17000305 RID: 773
		// (get) Token: 0x060011D8 RID: 4568
		// (set) Token: 0x060011D9 RID: 4569
		double chip_radial_real_thinning_factor { get; set; }

		// Token: 0x17000306 RID: 774
		// (get) Token: 0x060011DA RID: 4570
		// (set) Token: 0x060011DB RID: 4571
		double chip_axial_real_thinning_factor { get; set; }

		// Token: 0x17000307 RID: 775
		// (get) Token: 0x060011DC RID: 4572
		// (set) Token: 0x060011DD RID: 4573
		double Chip_Thinning_Factor { get; set; }

		// Token: 0x17000308 RID: 776
		// (get) Token: 0x060011DE RID: 4574
		// (set) Token: 0x060011DF RID: 4575
		double Corner_Strength_Factor { get; set; }

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060011E0 RID: 4576
		// (set) Token: 0x060011E1 RID: 4577
		List<FieldWarning> warning { get; set; }

		// Token: 0x1700030A RID: 778
		// (get) Token: 0x060011E2 RID: 4578
		// (set) Token: 0x060011E3 RID: 4579
		int CustomSFStatus { get; set; }

		// Token: 0x1700030B RID: 779
		// (get) Token: 0x060011E4 RID: 4580
		// (set) Token: 0x060011E5 RID: 4581
		Calculation.DFields Def { get; set; }

		// Token: 0x060011E6 RID: 4582
		void SetCustomSpeedsandFeeds();

		// Token: 0x060011E7 RID: 4583
		void sync_RPM_FEED(bool preset_SPEEDS = false);
	}
}

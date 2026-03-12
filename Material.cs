using System;
using System.Xml.Serialization;
using Newtonsoft.Json;

namespace HSMAdvisorDatabase.MainDataBase
{
	// Token: 0x0200002F RID: 47
	public class Material
	{
		// Token: 0x17000332 RID: 818
		// (get) Token: 0x060006F2 RID: 1778 RVA: 0x00009481 File Offset: 0x00007681
		// (set) Token: 0x060006F3 RID: 1779 RVA: 0x00009489 File Offset: 0x00007689
		[XmlElement(ElementName = "name")]
		[JsonProperty(PropertyName = "name")]
		public string Name { get; set; }

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060006F4 RID: 1780 RVA: 0x00009492 File Offset: 0x00007692
		// (set) Token: 0x060006F5 RID: 1781 RVA: 0x0000949A File Offset: 0x0000769A
		[XmlElement(ElementName = "id")]
		[JsonProperty(PropertyName = "id")]
		public string _Id { get; set; }

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060006F6 RID: 1782 RVA: 0x000094A3 File Offset: 0x000076A3
		// (set) Token: 0x060006F7 RID: 1783 RVA: 0x000094B1 File Offset: 0x000076B1
		[XmlIgnore]
		[JsonIgnore]
		public int Id
		{
			get
			{
				return Parse.ToInteger(this._Id, 0);
			}
			set
			{
				this._Id = Parse.ToString(value);
			}
		}

		// Token: 0x17000335 RID: 821
		// (get) Token: 0x060006F8 RID: 1784 RVA: 0x000094BF File Offset: 0x000076BF
		// (set) Token: 0x060006F9 RID: 1785 RVA: 0x000094C7 File Offset: 0x000076C7
		[XmlElement(ElementName = "sfm")]
		[JsonProperty(PropertyName = "sfm")]
		public string _Sfm { get; set; }

		// Token: 0x17000336 RID: 822
		// (get) Token: 0x060006FA RID: 1786 RVA: 0x000094D0 File Offset: 0x000076D0
		// (set) Token: 0x060006FB RID: 1787 RVA: 0x000094E6 File Offset: 0x000076E6
		[XmlIgnore]
		[JsonIgnore]
		public double Sfm
		{
			get
			{
				return Parse.ToDouble(this._Sfm, 0.0);
			}
			set
			{
				this._Sfm = Parse.ToString(value);
			}
		}

		// Token: 0x17000337 RID: 823
		// (get) Token: 0x060006FC RID: 1788 RVA: 0x000094F4 File Offset: 0x000076F4
		// (set) Token: 0x060006FD RID: 1789 RVA: 0x000094FC File Offset: 0x000076FC
		[XmlElement(ElementName = "max_sfm")]
		[JsonProperty(PropertyName = "max_sfm")]
		public string _Max_sfm { get; set; }

		// Token: 0x17000338 RID: 824
		// (get) Token: 0x060006FE RID: 1790 RVA: 0x00009505 File Offset: 0x00007705
		// (set) Token: 0x060006FF RID: 1791 RVA: 0x0000951B File Offset: 0x0000771B
		[XmlIgnore]
		[JsonIgnore]
		public double Max_sfm
		{
			get
			{
				return Parse.ToDouble(this._Max_sfm, 0.0);
			}
			set
			{
				this._Max_sfm = Parse.ToString(value);
			}
		}

		// Token: 0x17000339 RID: 825
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x00009529 File Offset: 0x00007729
		// (set) Token: 0x06000701 RID: 1793 RVA: 0x00009531 File Offset: 0x00007731
		[XmlElement(ElementName = "ipt")]
		[JsonProperty(PropertyName = "ipt")]
		public string _Ipt { get; set; }

		// Token: 0x1700033A RID: 826
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x0000953A File Offset: 0x0000773A
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x00009550 File Offset: 0x00007750
		[XmlIgnore]
		[JsonIgnore]
		public double Ipt
		{
			get
			{
				return Parse.ToDouble(this._Ipt, 0.0);
			}
			set
			{
				this._Ipt = Parse.ToString(value);
			}
		}

		// Token: 0x1700033B RID: 827
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x0000955E File Offset: 0x0000775E
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x00009566 File Offset: 0x00007766
		[XmlElement(ElementName = "ipt_carbide")]
		[JsonProperty(PropertyName = "ipt_carbide")]
		public string _Ipt_carbide { get; set; }

		// Token: 0x1700033C RID: 828
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x0000956F File Offset: 0x0000776F
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x00009585 File Offset: 0x00007785
		[XmlIgnore]
		[JsonIgnore]
		public double Ipt_carbide
		{
			get
			{
				return Parse.ToDouble(this._Ipt_carbide, 0.0);
			}
			set
			{
				this._Ipt_carbide = Parse.ToString(value);
			}
		}

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x00009593 File Offset: 0x00007793
		// (set) Token: 0x06000709 RID: 1801 RVA: 0x0000959B File Offset: 0x0000779B
		[XmlElement(ElementName = "hb")]
		[JsonProperty(PropertyName = "hb")]
		public string _Hb { get; set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x000095A4 File Offset: 0x000077A4
		// (set) Token: 0x0600070B RID: 1803 RVA: 0x000095BA File Offset: 0x000077BA
		[XmlIgnore]
		[JsonIgnore]
		public double Hb
		{
			get
			{
				return Parse.ToDouble(this._Hb, 0.0);
			}
			set
			{
				this._Hb = Parse.ToString(value);
			}
		}

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x000095C8 File Offset: 0x000077C8
		// (set) Token: 0x0600070D RID: 1805 RVA: 0x000095D0 File Offset: 0x000077D0
		[XmlElement(ElementName = "kp")]
		[JsonProperty(PropertyName = "kp")]
		public string _Kp { get; set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x000095D9 File Offset: 0x000077D9
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x000095EF File Offset: 0x000077EF
		[XmlIgnore]
		[JsonIgnore]
		public double Kp
		{
			get
			{
				return Parse.ToDouble(this._Kp, 0.0);
			}
			set
			{
				this._Kp = Parse.ToString(value);
			}
		}

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x06000710 RID: 1808 RVA: 0x000095FD File Offset: 0x000077FD
		// (set) Token: 0x06000711 RID: 1809 RVA: 0x00009605 File Offset: 0x00007805
		[XmlElement(ElementName = "group")]
		[JsonProperty(PropertyName = "group")]
		public string _Group { get; set; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x0000960E File Offset: 0x0000780E
		// (set) Token: 0x06000713 RID: 1811 RVA: 0x00009624 File Offset: 0x00007824
		[XmlIgnore]
		[JsonIgnore]
		public double Group
		{
			get
			{
				return Parse.ToDouble(this._Group, 0.0);
			}
			set
			{
				this._Group = Parse.ToString(value);
			}
		}

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x00009632 File Offset: 0x00007832
		// (set) Token: 0x06000715 RID: 1813 RVA: 0x0000963A File Offset: 0x0000783A
		[XmlElement(ElementName = "group_leader")]
		[JsonProperty(PropertyName = "group_leader")]
		public string _Group_leader { get; set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x00009643 File Offset: 0x00007843
		// (set) Token: 0x06000717 RID: 1815 RVA: 0x00009651 File Offset: 0x00007851
		[XmlIgnore]
		[JsonIgnore]
		public int Group_leader
		{
			get
			{
				return Parse.ToInteger(this._Group_leader, 0);
			}
			set
			{
				this._Group_leader = Parse.ToString(value);
			}
		}

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x0000965F File Offset: 0x0000785F
		// (set) Token: 0x06000719 RID: 1817 RVA: 0x00009667 File Offset: 0x00007867
		[XmlElement(ElementName = "min_hb")]
		[JsonProperty(PropertyName = "min_hb")]
		public string _Min_hb { get; set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00009670 File Offset: 0x00007870
		// (set) Token: 0x0600071B RID: 1819 RVA: 0x00009686 File Offset: 0x00007886
		[XmlIgnore]
		[JsonIgnore]
		public double Min_hb
		{
			get
			{
				return Parse.ToDouble(this._Min_hb, 0.0);
			}
			set
			{
				this._Min_hb = Parse.ToString(value);
			}
		}

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x0600071C RID: 1820 RVA: 0x00009694 File Offset: 0x00007894
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x0000969C File Offset: 0x0000789C
		[XmlElement(ElementName = "max_hb")]
		[JsonProperty(PropertyName = "max_hb")]
		public string _Max_hb { get; set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x000096A5 File Offset: 0x000078A5
		// (set) Token: 0x0600071F RID: 1823 RVA: 0x000096BB File Offset: 0x000078BB
		[XmlIgnore]
		[JsonIgnore]
		public double Max_hb
		{
			get
			{
				return Parse.ToDouble(this._Max_hb, 0.0);
			}
			set
			{
				this._Max_hb = Parse.ToString(value);
			}
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x000096C9 File Offset: 0x000078C9
		// (set) Token: 0x06000721 RID: 1825 RVA: 0x000096D1 File Offset: 0x000078D1
		[XmlElement(ElementName = "min_kp")]
		[JsonProperty(PropertyName = "min_kp")]
		public string _Min_kp { get; set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x000096DA File Offset: 0x000078DA
		// (set) Token: 0x06000723 RID: 1827 RVA: 0x000096F0 File Offset: 0x000078F0
		[XmlIgnore]
		[JsonIgnore]
		public double Min_kp
		{
			get
			{
				return Parse.ToDouble(this._Min_kp, 0.0);
			}
			set
			{
				this._Min_kp = Parse.ToString(value);
			}
		}

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000724 RID: 1828 RVA: 0x000096FE File Offset: 0x000078FE
		// (set) Token: 0x06000725 RID: 1829 RVA: 0x00009706 File Offset: 0x00007906
		[XmlElement(ElementName = "max_kp")]
		[JsonProperty(PropertyName = "max_kp")]
		public string _Max_kp { get; set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000726 RID: 1830 RVA: 0x0000970F File Offset: 0x0000790F
		// (set) Token: 0x06000727 RID: 1831 RVA: 0x00009725 File Offset: 0x00007925
		[XmlIgnore]
		[JsonIgnore]
		public double Max_kp
		{
			get
			{
				return Parse.ToDouble(this._Max_kp, 0.0);
			}
			set
			{
				this._Max_kp = Parse.ToString(value);
			}
		}

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000728 RID: 1832 RVA: 0x00009733 File Offset: 0x00007933
		// (set) Token: 0x06000729 RID: 1833 RVA: 0x0000973B File Offset: 0x0000793B
		[XmlElement(ElementName = "min_sfm")]
		[JsonProperty(PropertyName = "min_sfm")]
		public string _Min_sfm { get; set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x00009744 File Offset: 0x00007944
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x0000975A File Offset: 0x0000795A
		[XmlIgnore]
		[JsonIgnore]
		public double Min_sfm
		{
			get
			{
				return Parse.ToDouble(this._Min_sfm, 0.0);
			}
			set
			{
				this._Min_sfm = Parse.ToString(value);
			}
		}

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00009768 File Offset: 0x00007968
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x00009770 File Offset: 0x00007970
		[XmlElement(ElementName = "min_ipt")]
		[JsonProperty(PropertyName = "min_ipt")]
		public string _Min_ipt { get; set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00009779 File Offset: 0x00007979
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x0000978F File Offset: 0x0000798F
		[XmlIgnore]
		[JsonIgnore]
		public double Min_ipt
		{
			get
			{
				return Parse.ToDouble(this._Min_ipt, 0.0);
			}
			set
			{
				this._Min_ipt = Parse.ToString(value);
			}
		}

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x0000979D File Offset: 0x0000799D
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x000097A5 File Offset: 0x000079A5
		[XmlElement(ElementName = "max_ipt")]
		[JsonProperty(PropertyName = "max_ipt")]
		public string _Max_ipt { get; set; }

		// Token: 0x17000352 RID: 850
		// (get) Token: 0x06000732 RID: 1842 RVA: 0x000097AE File Offset: 0x000079AE
		// (set) Token: 0x06000733 RID: 1843 RVA: 0x000097C4 File Offset: 0x000079C4
		[XmlIgnore]
		[JsonIgnore]
		public double Max_ipt
		{
			get
			{
				return Parse.ToDouble(this._Max_ipt, 0.0);
			}
			set
			{
				this._Max_ipt = Parse.ToString(value);
			}
		}

		// Token: 0x17000353 RID: 851
		// (get) Token: 0x06000734 RID: 1844 RVA: 0x000097D2 File Offset: 0x000079D2
		// (set) Token: 0x06000735 RID: 1845 RVA: 0x000097DA File Offset: 0x000079DA
		[XmlElement(ElementName = "material_reduction")]
		[JsonProperty(PropertyName = "material_reduction")]
		public string _Material_reduction { get; set; }

		// Token: 0x17000354 RID: 852
		// (get) Token: 0x06000736 RID: 1846 RVA: 0x000097E3 File Offset: 0x000079E3
		// (set) Token: 0x06000737 RID: 1847 RVA: 0x000097F9 File Offset: 0x000079F9
		[XmlIgnore]
		[JsonIgnore]
		public double Material_reduction
		{
			get
			{
				return Parse.ToDouble(this._Material_reduction, 0.0);
			}
			set
			{
				this._Material_reduction = Parse.ToString(value);
			}
		}

		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06000738 RID: 1848 RVA: 0x00009807 File Offset: 0x00007A07
		// (set) Token: 0x06000739 RID: 1849 RVA: 0x0000980F File Offset: 0x00007A0F
		[XmlElement(ElementName = "material_ipt_reduction")]
		[JsonProperty(PropertyName = "material_ipt_reduction")]
		public string _Material_ipt_reduction { get; set; }

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x0600073A RID: 1850 RVA: 0x00009818 File Offset: 0x00007A18
		// (set) Token: 0x0600073B RID: 1851 RVA: 0x0000982E File Offset: 0x00007A2E
		[XmlIgnore]
		[JsonIgnore]
		public double Material_ipt_reduction
		{
			get
			{
				return Parse.ToDouble(this._Material_ipt_reduction, 0.0);
			}
			set
			{
				this._Material_ipt_reduction = Parse.ToString(value);
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x0600073C RID: 1852 RVA: 0x0000983C File Offset: 0x00007A3C
		// (set) Token: 0x0600073D RID: 1853 RVA: 0x00009844 File Offset: 0x00007A44
		[XmlElement(ElementName = "coating_reduction")]
		[JsonProperty(PropertyName = "coating_reduction")]
		public string _Coating_reduction { get; set; }

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x0600073E RID: 1854 RVA: 0x0000984D File Offset: 0x00007A4D
		// (set) Token: 0x0600073F RID: 1855 RVA: 0x00009863 File Offset: 0x00007A63
		[XmlIgnore]
		[JsonIgnore]
		public double Coating_reduction
		{
			get
			{
				return Parse.ToDouble(this._Coating_reduction, 0.0);
			}
			set
			{
				this._Coating_reduction = Parse.ToString(value);
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06000740 RID: 1856 RVA: 0x00009871 File Offset: 0x00007A71
		// (set) Token: 0x06000741 RID: 1857 RVA: 0x00009879 File Offset: 0x00007A79
		[XmlElement(ElementName = "uts")]
		[JsonProperty(PropertyName = "uts")]
		public string _Uts { get; set; }

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06000742 RID: 1858 RVA: 0x00009882 File Offset: 0x00007A82
		// (set) Token: 0x06000743 RID: 1859 RVA: 0x00009898 File Offset: 0x00007A98
		[XmlIgnore]
		[JsonIgnore]
		public double Uts
		{
			get
			{
				return Parse.ToDouble(this._Uts, 0.0);
			}
			set
			{
				this._Uts = Parse.ToString(value);
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06000744 RID: 1860 RVA: 0x000098A6 File Offset: 0x00007AA6
		// (set) Token: 0x06000745 RID: 1861 RVA: 0x000098AE File Offset: 0x00007AAE
		[XmlElement(ElementName = "mc")]
		[JsonProperty(PropertyName = "mc")]
		public string _Mc { get; set; }

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000746 RID: 1862 RVA: 0x000098B7 File Offset: 0x00007AB7
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x000098CD File Offset: 0x00007ACD
		[XmlIgnore]
		[JsonIgnore]
		public double Mc
		{
			get
			{
				return Parse.ToDouble(this._Mc, 0.0);
			}
			set
			{
				this._Mc = Parse.ToString(value);
			}
		}

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x000098DB File Offset: 0x00007ADB
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x000098E3 File Offset: 0x00007AE3
		[XmlElement(ElementName = "color")]
		[JsonProperty(PropertyName = "color")]
		public string _Color { get; set; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x000098EC File Offset: 0x00007AEC
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x000098FA File Offset: 0x00007AFA
		[XmlIgnore]
		[JsonIgnore]
		public int Color
		{
			get
			{
				return Parse.ToInteger(this._Color, 0);
			}
			set
			{
				this._Color = Parse.ToString(value);
			}
		}
	}
}

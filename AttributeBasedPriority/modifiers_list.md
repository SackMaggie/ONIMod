# ONI Modifiers Analysis

This is a formatted and categorized list of the modifiers dumped from `Db.Get().modifierInfos`. 
All items below are of type **Effect** and are active modifiers in the game.

## Traits & Innate Behaviors
These are permanent or semi-permanent modifiers based on the duplicant's identity or innate traits.
| ID | Attribute Affected | IsBad | Notes |
|:---|:---|:---:|:---|
| **Thriver** | Construction, Digging, Machinery, Athletics, Learning, Cooking, Caring, Strength, Art, Botanist, Ranching | `False` | Positive trait modifier |
| **Loner** | Construction, Digging, Machinery, Athletics, Learning, Cooking, Caring, Strength, Art, Botanist, Ranching, SpaceNavigation | `False` | Positive trait modifier (when alone) |
| **Claustrophobic** | StressDelta | `True` | Negative trait modifier |
| **StarryEyed** | QualityOfLife | `False` | Positive trait modifier |

## Sleep & Rest
| ID | Attribute Affected | IsBad | Notes |
|:---|:---|:---:|:---|
| **Sleep** | StaminaDelta, StressDelta | `False` | Standard sleeping |
| **FloorSleep** | StaminaDelta, StressDelta | `False` | Sleeping on floor |
| **RestfulSleep** | StaminaDelta, StressDelta | `False` | High quality sleep |
| **PeacefulSleep** | ImmuneLevelDelta, Learning | `False` | |
| **TerribleSleep** | ImmuneLevelDelta, Learning, Athletics, StressDelta | `True` | |
| **BadSleep** | ImmuneLevelDelta, StressDelta | `True` | |
| **BadSleepAfraidOfDark** | ImmuneLevelDelta, StressDelta | `True` | |
| **BadSleepMovement** | ImmuneLevelDelta, StressDelta | `True` | |
| **BadSleepCold** | StaminaDelta, ImmuneLevelDelta | `True` | |
| **NarcolepticSleep** | StaminaDelta, StressDelta | `False` | Narcolepsy trait sleep |
| **BedStamina** | StaminaDelta | `False` | |
| **LadderBedStamina** | StaminaDelta | `False` | |
| **LuxuryBedStamina** | StaminaDelta | `False` | |
| **BedroomStamina** | StaminaDelta | `False` | |
| **BarracksStamina** | StaminaDelta | `False` | |
| **LuxuryBarracksStamina**| StaminaDelta | `False` | |
| **SleepClinic** | Athletics, StaminaDelta | `False` | |

## Rooms & Environment (Quality of Life)
| ID | Attribute Affected | IsBad | Notes |
|:---|:---|:---:|:---|
| **RoomLatrine** | QualityOfLife | `False` | |
| **RoomBathroom** | QualityOfLife | `False` | |
| **RoomMessHall** | QualityOfLife | `False` | |
| **RoomGreatHall** | QualityOfLife | `False` | |
| **RoomBanquetHall** | QualityOfLife | `False` | |
| **RoomBarracks** | QualityOfLife | `False` | |
| **RoomBedroom** | QualityOfLife | `False` | |
| **RoomPrivateBedroom**| QualityOfLife | `False` | |
| **RoomPark** | QualityOfLife | `False` | |
| **RoomNatureReserve** | QualityOfLife | `False` | |
| **DecorMinus1** to **Decor5**| QualityOfLife | `False` | Decor morale shifts |

## Food & Digestion
| ID | Attribute Affected | IsBad | Notes |
|:---|:---|:---:|:---|
| **WellFed** | StressDelta | `False` | |
| **StaleFood** | StressDelta | `True` | |
| **AteFrozenFood** | QualityOfLife | `True` | |
| **GoodEats** | Athletics, StressDelta | `False` | |
| **HotStuff** | Athletics, Strength, Sneezyness, StressDelta | `False` | Pepper bread / Spicy food |
| **Thirsty** | StaminaDelta, Athletics | `False` | |
| **EdibleMinus3** to **Edible3**| QualityOfLife | `False` | Food quality morale shifts |
| **MessTableSalt** | QualityOfLife | `False` | |
| **MessCaviar** | QualityOfLife, StressDelta | `False` | |
| **CommunalDining** | QualityOfLife | `False` | |

## Sickness, Stress & Physical Ailments
| ID | Attribute Affected | IsBad | Notes |
|:---|:---|:---:|:---|
| **Vomiting** | StressDelta, CaloriesDelta, ToxicityDelta | `True` | |
| **Diarrhea** | ToiletEfficiency, BladderDelta | `True` | |
| **MentalBreak** | StressDelta | `True` | |
| **Mourning** | StressDelta | `True` | |
| **LightWounds** | Athletics | `True` | Also Moderate/Severe variations |
| **LightWoundsCritter**| Athletics | `True` | Also Moderate/Severe variations |
| **SoreBack** | Athletics | `True` | |
| **WasAttacked** | StressDelta | `True` | |
| **WailedAt** | StressDelta | `True` | |
| **PoppedEarDrums** | StressDelta | `True` | |
| **MinorIrritation** | StressDelta | `True` | |
| **MajorIrritation** | StressDelta | `True` | |
| **ContaminatedLungs** | AirConsumptionRate | `True` | |

## Temperature & Elements
| ID | Attribute Affected | IsBad | Notes |
|:---|:---|:---:|:---|
| **WarmAir** | StressDelta, StaminaDelta, Athletics | `True` | |
| **ColdAir** | StressDelta, StaminaDelta, Athletics | `True` | |
| **Hypothermia** | StressDelta | `True` | |
| **Hyperthermia** | StressDelta | `True` | |
| **WetFeet** | StressDelta, StaminaDelta | `True` | |
| **SoakingWet** | StressDelta, StaminaDelta | `True` | |
| **SteppedInContaminatedWater**| StressDelta | `True` | |
| **LowOxygen** | StressDelta | `True` | |
| **NoOxygen** | StressDelta | `True` | |
| **UnderWater** | Athletics | `True` | |
| **Sunlight_Pleasant** | StressDelta | `False` | |
| **Sunlight_Burning** | StressDelta | `True` | |

## Recreation & Morale
| ID | Attribute Affected | IsBad | Notes |
|:---|:---|:---:|:---|
| **Break1** to **Break5** | QualityOfLife | `False` | Downtime blocks |
| **ArcadePlaying** / **PlayedArcade**| StressDelta, QualityOfLife | `False` | |
| **Dancing** / **Danced** | StressDelta, QualityOfLife | `False` | |
| **Espresso** | QualityOfLife, Athletics | `False` | |
| **Juicer** | QualityOfLife, Strength | `False` | |
| **MechanicalSurfing** | StressDelta, QualityOfLife | `False` | |
| **Sauna** | StressDelta, QualityOfLife | `False` | |
| **HotTub** | StressDelta, QualityOfLife | `False` | |
| **SodaFountain** | QualityOfLife, Learning | `False` | |
| **VerticalWindTunnel** | StressDelta, QualityOfLife | `False` | |
| **BeachChairRelaxing** | StaminaDelta, StressDelta | `False` | |
| **TelephoneChat** | QualityOfLife | `False` | Also Babble / LongDistance |
| **GoodConversation** | StressDelta | `False` | |
| **Greeting** / **Hugged** | StressDelta | `False` | |
| **SmelledFlowers** | StressDelta | `False` | |

## Medical & Recovery
| ID | Attribute Affected | IsBad | Notes |
|:---|:---|:---:|:---|
| **MedicalCot** | HitPointsDelta, StressDelta, BreathDelta | `False` | |
| **MedicalCotDoctored** | HitPointsDelta, DoctoredLevel, StressDelta, BreathDelta | `False` | |
| **Rejuvenator** | DiseaseCureSpeed, StressDelta, BreathDelta | `False` | |
| **Medicine_GenericPill** | DiseaseCureSpeed | `False` | |
| **Medicine_BasicBooster**| GermResistance | `False` | |
| **FoodSicknessRecovery** | | `False` | |
| **SlimeSicknessRecovery**| | `False` | |
| **ZombieSicknessRecovery**| | `False` | |

## Radiation
| ID | Attribute Affected | IsBad | Notes |
|:---|:---|:---:|:---|
| **RadiationExposureMinor**| StaminaDelta, ToiletEfficiency | `True` | Also Major/Extreme variations |
| **BionicRadiationExposureMinor**| Athletics | `True` | Also Major/Extreme variations |
| **Medicine_BasicRadPill**| RadiationRecovery | `False` | |
| **SeafoodRadiationResistance**| RadiationResistance | `False` | |

## Miscellaneous & Status
| ID | Attribute Affected | IsBad | Notes |
|:---|:---|:---:|:---|
| **AnewHope** | StressDelta, QualityOfLife | `False` | Early game morale boost |
| **NewCrewArrival** | StressDelta | `False` | |
| **FullBladder** | StressDelta | `True` | |
| **StressfulyEmptyingBladder**| BladderDelta, StressDelta | `True` | |
| **RedAlert** | StressDelta | `True` | |
| **SmelledPutridOdour** | StressDelta | `True` | |
| **SmelledStinky** | StressDelta | `True` | |
| **Showered** | QualityOfLife | `False` | |
| **CarpetFeet** | StressDelta | `False` | |
| **SoiledSuit** | StressDelta | `True` | |
| **CryFace** | Decor | `True` | |
| **NoisePeaceful** | StressDelta, Learning | `False` | |
| **NoiseMinor/Major** | StressDelta, Learning | `True` | |
| **WorkEncouraged** | StressDelta | `False` | |
| **DuplicantGotMilk** | StressDelta, QualityOfLife | `False` | |
| **SpaceTourist** | QualityOfLife, Learning, Machinery, Cooking, Construction, Athletics, Strength, Caring, Digging, Art, Botanist, Ranching | `False` | |
| **SpaceBuzz** | QualityOfLife, StressDelta | `True` | (IsBad is True) |
| **IsSparkleStreaker** | Athletics | `False` | Overjoyed response |
| **IsRoboDancer** | Machinery | `False` | Overjoyed response |
| **IsJoySinger** | Machinery, Construction, Strength | `False` | Overjoyed response |
| **HasBalloon** | Art, Learning, Cooking, Caring, Botanist, Ranching | `False` | Overjoyed response |
| **PowerTinker** | GeneratorOutput | `False` | |
| **FarmTinker** | MaturityDelta, Maturity2Delta | `False` | |
| **MachineTinker** | MachinerySpeed | `False` | |
| **Charging** | InternalBatteryDelta | `False` | Bionic / Bot |

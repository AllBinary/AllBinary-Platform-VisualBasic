' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class TimeTypeTest

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function millisForHourLocal(ByVal hour As Integer) As Long
        Dim cal As Calendar = Calendar.getInstance()
        cal.[set](Calendar.f_HOUR_OF_DAY, hour)
        cal.[set](Calendar.f_MINUTE, 0)
        cal.[set](Calendar.f_SECOND, 0)
        cal.[set](Calendar.f_MILLISECOND, 0)
        Return cal.getTimeInMillis()
        End Function
    

        Public Overridable Overloads Sub isNight_returnsTrue_for_hours_less_than_6()
        For Each h As Integer In JR.toArray(New Integer() {0, 1, 2, 3, 4, 5})
            Dim util As TimeTypeUtil = New TestableTimeTypeUtil(h)
            Assertions.assertTrue(util.isNight(), "Expected night for hour=" & JR.str(h))
        jcontinue1:
        Next
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub isNight_returnsTrue_for_hours_greater_than_18()
        For Each h As Integer In JR.toArray(New Integer() {19, 20, 21, 22, 23})
            Dim util As TimeTypeUtil = New TestableTimeTypeUtil(h)
            Assertions.assertTrue(util.isNight(), "Expected night for hour=" & JR.str(h))
        jcontinue2:
        Next
        jbreak2:
        End Sub
    

        Public Overridable Overloads Sub isNight_returnsFalse_for_boundary_hours_6_and_18()
        For Each h As Integer In JR.toArray(New Integer() {6, 18})
            Dim util As TimeTypeUtil = New TestableTimeTypeUtil(h)
            Assertions.assertFalse(util.isNight(), "Expected day for boundary hour=" & JR.str(h))
        jcontinue3:
        Next
        jbreak3:
        End Sub
    

        Public Overridable Overloads Sub getNightOrDay_returns_expected_label()
        Dim nightUtil As TimeTypeUtil = New TestableTimeTypeUtil(0)
        Assertions.assertEquals(nightUtil.f_NIGHT, nightUtil.getNightOrDay())
        Dim dayUtil As TimeTypeUtil = New TestableTimeTypeUtil(12)
        Assertions.assertEquals(dayUtil.f_DAY, dayUtil.getNightOrDay())
        End Sub
    

        Public Overridable Overloads Sub getHourOfDay_long_converts_epoch_to_local_hour()
        Dim util As TimeTypeUtil = New TimeTypeUtil()
        For Each h As Integer In JR.toArray(New Integer() {0, 6, 12, 18, 23})
            Dim millis As Long = TimeTypeTest.millisForHourLocal(h)
            Assertions.assertEquals(h, util.getHourOfDay(millis), "Hour mismatch for h=" & JR.str(h))
        jcontinue4:
        Next
        jbreak4:
        End Sub
    

        Public Overridable Overloads Sub isNight_long_expected_ranges()
        Dim util As TimeTypeUtil = New TimeTypeUtil()
        For Each h As Integer In JR.toArray(New Integer() {0, 1, 2, 3, 4, 5, 19, 20, 21, 22, 23})
            Dim millis As Long = TimeTypeTest.millisForHourLocal(h)
            Assertions.assertTrue(util.isNight(millis), "Expected night for hour=" & JR.str(h))
        jcontinue5:
        Next
        jbreak5:
        For Each h As Integer In JR.toArray(New Integer() {6, 7, 12, 18})
            Dim millis As Long = TimeTypeTest.millisForHourLocal(h)
            Assertions.assertFalse(util.isNight(millis), "Expected day for hour=" & JR.str(h))
        jcontinue6:
        Next
        jbreak6:
        End Sub
    

        Public Overridable Overloads Sub getNightOrDay_long_consistency()
        Dim util As TimeTypeUtil = New TimeTypeUtil()
        Dim nightMillis As Long = TimeTypeTest.millisForHourLocal(0)
        Dim dayMillis As Long = TimeTypeTest.millisForHourLocal(12)
        Assertions.assertEquals(util.f_NIGHT, util.getNightOrDay(nightMillis))
        Assertions.assertEquals(util.f_DAY, util.getNightOrDay(dayMillis))
        End Sub
    

        Public Overridable Overloads Sub boundaries_day_for_long_based_api()
        Dim util As TimeTypeUtil = New TimeTypeUtil()
        For Each h As Integer In JR.toArray(New Integer() {6, 18})
            Dim millis As Long = TimeTypeTest.millisForHourLocal(h)
            Assertions.assertFalse(util.isNight(millis))
            Assertions.assertEquals(util.f_DAY, util.getNightOrDay(millis))
        jcontinue7:
        Next
        jbreak7:
        End Sub
    

        Public Overridable Overloads Sub constants_accessible_and_stable()
        Dim util As TimeTypeUtil = New TimeTypeUtil()
        Assertions.assertEquals("Night", util.f_NIGHT)
        Assertions.assertEquals("Day", util.f_DAY)
        End Sub
    

        Public Overridable Overloads Sub getInstance_returns_same_singleton()
        Dim a As TimeTypeUtil = TimeTypeUtil.getInstance()
        Dim b As TimeTypeUtil = TimeTypeUtil.getInstance()
        Assertions.assertSame(a, b)
        End Sub
    End Class

    Public Class TestableTimeTypeUtil
        Inherits TimeTypeUtil
        Public f_hour As Integer
        

        Public Sub New(ByVal hour As Integer)
            Me.f_hour = hour
        End Sub
        

        Public Overridable Overloads Function getHourOfDay() As Integer
            Return Me.f_hour
        End Function
    End Class

End Namespace


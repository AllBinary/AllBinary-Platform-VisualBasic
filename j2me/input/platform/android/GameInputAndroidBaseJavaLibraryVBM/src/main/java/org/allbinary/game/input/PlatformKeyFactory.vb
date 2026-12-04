' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class PlatformKeyFactory
        Public f_androidKeyFactory As AndroidKeyFactory
        Public Shared f_instance As Object

        Shared Sub New()
            PlatformKeyFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Public Sub New()
            Me.jfields_PlatformKeyFactory()
        End Sub

        Private Sub jfields_PlatformKeyFactory()
            Me.f_androidKeyFactory = ActivityFractureControllerUtilFactory.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As PlatformKeyFactory
        If JR.same(PlatformKeyFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            PlatformKeyFactory.f_instance = New PlatformKeyFactory()
        End If
        Return CType(PlatformKeyFactory.f_instance, PlatformKeyFactory)
        End Function
    

        Public Overridable Overloads Function getString(ByVal keyCode As Integer) As String
        Return AndroidGameKey.getString(keyCode)
        End Function
    

        Public Overridable Overloads Function isSubmission(ByVal input_ As Input) As Boolean
        Return Me.f_androidKeyFactory.isSubmission(input_)
        End Function
    

        Public Overridable Overloads Function isDelete(ByVal input_ As Input) As Boolean
        Return Me.f_androidKeyFactory.isDelete(input_)
        End Function
    

        Public Overridable Overloads Function isBackSpace(ByVal input_ As Input) As Boolean
        Return Me.f_androidKeyFactory.isBackSpace(input_)
        End Function
    

        Public Overridable Overloads Function isLeft(ByVal input_ As Input) As Boolean
        Return Me.f_androidKeyFactory.isLeft(input_)
        End Function
    

        Public Overridable Overloads Function isRight(ByVal input_ As Input) As Boolean
        Return Me.f_androidKeyFactory.isRight(input_)
        End Function
    

        Public Overridable Overloads Function isUp(ByVal input_ As Input) As Boolean
        Return Me.f_androidKeyFactory.isUp(input_)
        End Function
    

        Public Overridable Overloads Function isDown(ByVal input_ As Input) As Boolean
        Return Me.f_androidKeyFactory.isDown(input_)
        End Function
    

        Public Overridable Overloads Function isEnter(ByVal input_ As Input) As Boolean
        Return Me.f_androidKeyFactory.isEnter(input_)
        End Function
    End Class

End Namespace


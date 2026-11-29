' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class PlatformKeyFactory
        Public Shared f_instance As Object

        Shared Sub New()
            PlatformKeyFactory.f_instance = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As PlatformKeyFactory
        If JR.same(PlatformKeyFactory.f_instance, NullUtil.getInstance().f_NULL_OBJECT) Then
            PlatformKeyFactory.f_instance = New PlatformKeyFactory()
        End If
        Return CType(PlatformKeyFactory.f_instance, PlatformKeyFactory)
        End Function
    

        Public Overridable Overloads Function getString(ByVal keyCode As Integer) As String
        Return J2MEGameKey.getString(keyCode)
        End Function
    

        Public Overridable Overloads Function isSubmission(ByVal input As Input) As Boolean
        Return J2MEKeyFactory.getInstance().isSubmission(input)
        End Function
    

        Public Overridable Overloads Function isDelete(ByVal input As Input) As Boolean
        Return J2MEKeyFactory.getInstance().isDelete(input)
        End Function
    

        Public Overridable Overloads Function isBackSpace(ByVal input As Input) As Boolean
        Return J2MEKeyFactory.getInstance().isBackSpace(input)
        End Function
    

        Public Overridable Overloads Function isLeft(ByVal input As Input) As Boolean
        Return J2MEKeyFactory.getInstance().isLeft(input)
        End Function
    

        Public Overridable Overloads Function isRight(ByVal input As Input) As Boolean
        Return J2MEKeyFactory.getInstance().isRight(input)
        End Function
    

        Public Overridable Overloads Function isUp(ByVal input As Input) As Boolean
        Return J2MEKeyFactory.getInstance().isUp(input)
        End Function
    

        Public Overridable Overloads Function isDown(ByVal input As Input) As Boolean
        Return J2MEKeyFactory.getInstance().isDown(input)
        End Function
    

        Public Overridable Overloads Function isEnter(ByVal input As Input) As Boolean
        Return J2MEKeyFactory.getInstance().isEnter(input)
        End Function
    End Class

End Namespace


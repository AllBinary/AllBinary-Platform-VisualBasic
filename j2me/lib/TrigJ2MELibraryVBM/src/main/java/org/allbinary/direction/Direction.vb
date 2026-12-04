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

    Public Class Direction
        Public f_name As String
        Public f_otherName As String
        Public f_value As Integer
        Public f_frameFactor As Integer
        Public Shared f_directionArray As Direction()

        Shared Sub New()
            Direction.f_directionArray = New Direction((13) - 1) {}
        End Sub
    

        Public Sub New(ByVal name As String, ByVal otherName As String, ByVal value As Integer, ByVal frameFactor As Integer)
        Me.f_name = name
        Me.f_otherName = otherName
        Me.f_value = value
        Me.f_frameFactor = frameFactor
        Direction.f_directionArray(value) = Me
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal direction_ As Integer) As Direction
        Return Direction.f_directionArray(direction_)
        End Function
    

        Public Overridable Overloads Function getValue() As Integer
        Return Me.f_value
        End Function
    

        Public Overridable Overloads Function getFrameFactor() As Integer
        Return Me.f_frameFactor
        End Function
    

        Public Overridable Overloads Function getOtherName() As String
        Return Me.f_otherName
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Direction: ")
        stringBuffer.append(Me.getName())
        stringBuffer.append(" Or: ")
        stringBuffer.append(Me.getOtherName())
        stringBuffer.append(" Value: ")
        stringBuffer.appendint(Me.f_value)
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace


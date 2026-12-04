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

    Public Class BufferedImageInfo
        Public f_width As Integer
        Public f_height As Integer
        Public f_type As Integer
    

        Public Sub New(ByVal width As Integer, ByVal height As Integer, ByVal type As Integer)
        Me.f_width = width
        Me.f_height = height
        Me.f_type = type
        End Sub
    

        Public Overridable Overloads Function getWidth() As Integer
        Return Me.f_width
        End Function
    

        Public Overridable Overloads Sub setWidth(ByVal width As Integer)
        Me.f_width = width
        End Sub
    

        Public Overridable Overloads Function getHeight() As Integer
        Return Me.f_height
        End Function
    

        Public Overridable Overloads Sub setHeight(ByVal height As Integer)
        Me.f_height = height
        End Sub
    

        Public Overridable Overloads Function [getType]() As Integer
        Return Me.f_type
        End Function
    

        Public Overridable Overloads Sub setType(ByVal type As Integer)
        Me.f_type = type
        End Sub
    

        Public Overrides Function ToString() As String
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("BufferedImageInfo -")
        stringBuffer.append(commonLabels_.f_WIDTH_LABEL)
        stringBuffer.appendint(Me.getWidth())
        stringBuffer.append(commonLabels_.f_HEIGHT_LABEL)
        stringBuffer.appendint(Me.getHeight())
        stringBuffer.append(" Type: ")
        stringBuffer.appendint(Me.[getType]())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace


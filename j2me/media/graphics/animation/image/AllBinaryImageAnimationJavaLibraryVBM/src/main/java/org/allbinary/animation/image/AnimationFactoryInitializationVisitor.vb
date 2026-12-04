' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class AnimationFactoryInitializationVisitor
        Public f_width As Integer
        Public f_height As Integer
        Public f_dx As Integer
        Public f_dy As Integer
        Public f_originalDx As Integer
        Public f_originalDy As Integer

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub visit()
        End Sub
    

        Public Overrides Function ToString() As String
        Dim commonSeps_ As CommonSeps = CommonSeps.getInstance()
        Dim commonLabels_ As CommonLabels = CommonLabels.getInstance()
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(PositionStrings.getInstance().f_DX_LABEL).appendfloat(CSng(Me.f_dx))
        stringBuffer.append(PositionStrings.getInstance().f_DY_LABEL).appendfloat(CSng(Me.f_dy))
        stringBuffer.append(commonLabels_.f_WIDTH_LABEL)
        stringBuffer.appendint(Me.f_width)
        stringBuffer.append(commonSeps_.f_SPACE)
        stringBuffer.append(commonLabels_.f_HEIGHT_LABEL)
        stringBuffer.appendint(Me.f_height)
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace


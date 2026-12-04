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

    Public Class Vertex
        Public f_x As BasicDecimal
        Public f_y As BasicDecimal
        Public f_z As BasicDecimal

        Private Sub jfields_Vertex()
            Me.f_x = New BasicDecimal(0)
            Me.f_y = New BasicDecimal(0)
            Me.f_z = New BasicDecimal(0)
        End Sub
    

        Public Sub New()
            Me.jfields_Vertex()
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        Dim positionStrings_ As PositionStrings = PositionStrings.getInstance()
        stringBuffer.append(positionStrings_.f_X_LABEL)
        stringBuffer.append(JR.toString(Me.f_x))
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(positionStrings_.f_Y_LABEL)
        stringBuffer.append(JR.toString(Me.f_y))
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(positionStrings_.f_Z_LABEL)
        stringBuffer.append(JR.toString(Me.f_z))
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace


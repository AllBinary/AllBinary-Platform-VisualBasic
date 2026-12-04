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

    Public Class KeyValueDrawCharArray
        Implements UpdateMyFontInterface
        Public f_myFontProcessor As MyFontProcessor
        Public f_LABEL As String
        Public f_labelX As Integer
        Public f_valueX As Integer
        Public f_value As Char()
        Public f_len As Integer

        Private Sub jfields_KeyValueDrawCharArray()
            Me.f_myFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_value = CharArrayFactory.getInstance().getZeroCharArray()
        End Sub
    

        Public Sub New(ByVal label As String, ByVal x As Integer)
            Me.jfields_KeyValueDrawCharArray()
        Me.f_LABEL = label
        Me.f_labelX = x
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim labelWidth As Integer = graphics_.getFont().stringWidth(Me.f_LABEL) - JString.length(Me.f_LABEL)
        Me.f_valueX = labelWidth + Me.f_labelX
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overridable Overloads Sub paint(ByVal graphics_ As Graphics, ByVal y As Integer)
        Me.f_myFontProcessor.process(graphics_)
        graphics_.drawString(Me.f_LABEL, Me.f_labelX, y, 0)
        graphics_.drawChars(Me.f_value, 0, Me.f_len, Me.f_valueX, y, 0)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal value As Char(), ByVal len As Integer)
        Me.f_value = value
        Me.f_len = len
        End Sub

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace


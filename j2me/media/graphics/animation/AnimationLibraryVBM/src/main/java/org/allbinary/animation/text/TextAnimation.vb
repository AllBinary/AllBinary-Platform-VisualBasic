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

    Public Class TextAnimation
        Inherits IndexedAnimation
        Implements UpdateMyFontInterface
        Public f_updateMyFontProcessor As MyFontProcessor
        Public f_myFontProcessor As MyFontProcessor
        Public f_textArrayP As String()
        Public f_anchor As Integer
        Public f_fontHeight As Integer
        Public f_offsetY As Integer
        Public f_textChangeListener As TextChangeListener

        Private Sub jfields_TextAnimation()
            Me.f_updateMyFontProcessor = New UpdateMyFontProcessor(Me)
            Me.f_myFontProcessor = Me.f_updateMyFontProcessor
            Me.f_textArrayP = StringUtil.getInstance().f_ONE_EMPTY_STRING_ARRAY
            Me.f_anchor = Anchor.f_TOP_LEFT
            Me.f_fontHeight = 0
            Me.f_offsetY = 0
            Me.f_textChangeListener = TextChangeListener.getInstance()
        End Sub
    

        Public Sub New(ByVal text As String, ByVal animationBehavior_ As AnimationBehavior)
            MyBase.New(animationBehavior_)
            Me.jfields_TextAnimation()
        
        Me.setText(text)
        End Sub
    

        Public Overridable Overloads Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Me.f_fontHeight = font_.getHeight()
        Dim adjustedFontHeight As Integer = JR.d2i(-((Me.f_fontHeight * 2.00R)))
        Me.f_offsetY = If(SWTJOGLProcessor.getInstance().isJOGL(), adjustedFontHeight, 0)
        Me.f_textChangeListener.onMeasure()
        Me.f_textChangeListener = TextChangeListener.getInstance()
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub nextFrame()
        End Sub
    

        Public Overloads Overrides Sub paintXY(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_myFontProcessor.process(graphics_)
        Me.paintXYNoUpdate(graphics_, x, y)
        End Sub
    

        Public Overridable Overloads Sub paintXYNoUpdate(ByVal graphics_ As Graphics, ByVal x As Integer, ByVal y As Integer)
        Me.f_basicSetColorUtil.setBasicColorP3(graphics_, Me.getBasicColorP(), Me.getColor())
        Dim size As Integer = Me.f_textArrayP.Length
        If True Then
        Dim index As Integer = 0
        Do While index < size
            graphics_.drawString(Me.f_textArrayP(index), x, (y + Me.f_offsetY) + (index * Me.f_fontHeight), Me.f_anchor)
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub setTextWithOnMeasure(ByVal text As String, ByVal textChangeListener_ As TextChangeListener)
        Me.setText(text)
        Me.f_textChangeListener = textChangeListener_
        End Sub
    

        Public Overridable Overloads Sub setText(ByVal text As String)
        Dim list As BasicArrayList = New BasicArrayListD()
        If JString.length(text) > 0 Then
            Dim index As Integer = 0
            Dim startIndex As Integer = 0
            Dim endIndex As Integer = 0
            Do While index >= 0
                startIndex = index
                index = JString.indexOf(text, ChrW(10), startIndex)
                endIndex = index
                If index < 0 Then
                    endIndex = JString.length(text)
                End If
                list.add(JString.substring(text, startIndex, endIndex))
                If index < 0 Then
                    GoTo jbreak2
                End If
                index += 1
            jcontinue2:
            Loop
            jbreak2:
        End If
        If list.size() > 0 Then
            Dim textArray As String() = New String((list.size()) - 1) {}
            Dim size As Integer = list.size()
            If True Then
            Dim index_f As Integer = 0
            Do While index_f < size
                textArray(index_f) = CType(list.[get](index_f), String)
            jcontinue3:
                index_f += 1
            Loop
            End If
            jbreak3:
            Me.f_textArrayP = textArray
        Else
            Me.f_textArrayP = StringUtil.getInstance().f_ONE_EMPTY_STRING_ARRAY
        End If
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        End Sub
    

        Public Overridable Overloads Function getTextArray() As String()
        Return Me.f_textArrayP
        End Function
    

        Public Overridable Overloads Function getFontHeight() As Integer
        Return Me.f_fontHeight
        End Function

        Private Sub jimpl_UpdateMyFontInterface_updateMeasurement_1(ByVal jp0 As Graphics) Implements UpdateMyFontInterface.updateMeasurement
            Me.updateMeasurement(jp0)
        End Sub
    End Class

End Namespace


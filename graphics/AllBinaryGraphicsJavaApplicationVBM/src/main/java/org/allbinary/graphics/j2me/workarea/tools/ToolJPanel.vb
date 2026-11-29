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

    Public Class ToolJPanel
        Inherits JPanel
        Public f_arcJButton As JButton
        Public f_charJButton As JButton
        Public f_colorJList As JList
        Public f_colorJPanel As JPanel
        Public f_dottedArcJButton As JButton
        Public f_dottedFillArcJButton As JButton
        Public f_dottedFillRectJButton As JButton
        Public f_dottedFillRountRectJButton As JButton
        Public f_dottedLineJButton As JButton
        Public f_dottedRectButton As JButton
        Public f_fillArcJButton As JButton
        Public f_fillRectJButton As JButton
        Public f_fillRoundRectJButton As JButton
        Public f_imageJButton As JButton
        Public f_lineJButton As JButton
        Public f_rectJButton As JButton
        Public f_roundRectJButton As JButton
        Public f_stringJButton As JButton
    

        Public Sub New()
        Me.initComponents()
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_lineJButton = New JButton()
        Me.f_rectJButton = New JButton()
        Me.f_arcJButton = New JButton()
        Me.f_stringJButton = New JButton()
        Me.f_charJButton = New JButton()
        Me.f_roundRectJButton = New JButton()
        Me.f_imageJButton = New JButton()
        Me.f_fillArcJButton = New JButton()
        Me.f_fillRectJButton = New JButton()
        Me.f_fillRoundRectJButton = New JButton()
        Me.f_dottedLineJButton = New JButton()
        Me.f_dottedRectButton = New JButton()
        Me.f_dottedArcJButton = New JButton()
        Me.f_dottedFillRectJButton = New JButton()
        Me.f_dottedFillArcJButton = New JButton()
        Me.f_dottedFillRountRectJButton = New JButton()
        Me.f_colorJPanel = New JPanel()
        Me.f_colorJList = New JList()
        Me.setLayout(New GridLayout(17, 1))
        Me.f_lineJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_lineJButton.setText(LinesGraphicItem.getStaticName())
        Me.f_lineJButton.addMouseListener(New ToolJPanel_jAnon1(Me))
        Me.add(Me.f_lineJButton)
        Me.f_rectJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_rectJButton.setText("Rect")
        Me.f_rectJButton.addMouseListener(New ToolJPanel_jAnon2(Me))
        Me.add(Me.f_rectJButton)
        Me.f_arcJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_arcJButton.setText("Arc")
        Me.f_arcJButton.addMouseListener(New ToolJPanel_jAnon3(Me))
        Me.add(Me.f_arcJButton)
        Me.f_stringJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_stringJButton.setText("String")
        Me.f_stringJButton.addMouseListener(New ToolJPanel_jAnon4(Me))
        Me.add(Me.f_stringJButton)
        Me.f_charJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_charJButton.setText("Char")
        Me.f_charJButton.addMouseListener(New ToolJPanel_jAnon5(Me))
        Me.add(Me.f_charJButton)
        Me.f_roundRectJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_roundRectJButton.setText("Round Rect")
        Me.f_roundRectJButton.addMouseListener(New ToolJPanel_jAnon6(Me))
        Me.add(Me.f_roundRectJButton)
        Me.f_imageJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_imageJButton.setText("Image")
        Me.f_imageJButton.addMouseListener(New ToolJPanel_jAnon7(Me))
        Me.add(Me.f_imageJButton)
        Me.f_fillArcJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_fillArcJButton.setText("Fill Arc")
        Me.f_fillArcJButton.addMouseListener(New ToolJPanel_jAnon8(Me))
        Me.add(Me.f_fillArcJButton)
        Me.f_fillRectJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_fillRectJButton.setText("Fill Rect")
        Me.f_fillRectJButton.addMouseListener(New ToolJPanel_jAnon9(Me))
        Me.add(Me.f_fillRectJButton)
        Me.f_fillRoundRectJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_fillRoundRectJButton.setText("Fill Rnd Rect")
        Me.f_fillRoundRectJButton.addMouseListener(New ToolJPanel_jAnon10(Me))
        Me.add(Me.f_fillRoundRectJButton)
        Me.f_dottedLineJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_dottedLineJButton.setText("Dot Line")
        Me.f_dottedLineJButton.addMouseListener(New ToolJPanel_jAnon11(Me))
        Me.add(Me.f_dottedLineJButton)
        Me.f_dottedRectButton.setFont(New Font("Dialog", 0, 10))
        Me.f_dottedRectButton.setText("Dot Rect")
        Me.f_dottedRectButton.addMouseListener(New ToolJPanel_jAnon12(Me))
        Me.add(Me.f_dottedRectButton)
        Me.f_dottedArcJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_dottedArcJButton.setText("Dot Arc")
        Me.f_dottedArcJButton.addMouseListener(New ToolJPanel_jAnon13(Me))
        Me.add(Me.f_dottedArcJButton)
        Me.f_dottedFillRectJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_dottedFillRectJButton.setText("Dot Fill Rect")
        Me.f_dottedFillRectJButton.addMouseListener(New ToolJPanel_jAnon14(Me))
        Me.add(Me.f_dottedFillRectJButton)
        Me.f_dottedFillArcJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_dottedFillArcJButton.setText("Dot Fill Arc")
        Me.f_dottedFillArcJButton.addMouseListener(New ToolJPanel_jAnon15(Me))
        Me.add(Me.f_dottedFillArcJButton)
        Me.f_dottedFillRountRectJButton.setFont(New Font("Dialog", 0, 10))
        Me.f_dottedFillRountRectJButton.setText("Dot Fill Rnd Rect")
        Me.f_dottedFillRountRectJButton.addMouseListener(New ToolJPanel_jAnon16(Me))
        Me.add(Me.f_dottedFillRountRectJButton)
        Me.f_colorJPanel.setLayout(New GridLayout(1, 1))
        Me.f_colorJPanel.add(Me.f_colorJList)
        Me.add(Me.f_colorJPanel)
        End Sub
    

        Public Overloads Sub dottedFillRountRectJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_dottedFillRountRectJButton.getText())
        End Sub
    

        Public Overloads Sub dottedFillArcJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_dottedFillArcJButton.getText())
        End Sub
    

        Public Overloads Sub dottedFillRectJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_dottedFillRectJButton.getText())
        End Sub
    

        Public Overloads Sub dottedArcJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_dottedArcJButton.getText())
        End Sub
    

        Public Overloads Sub dottedRectButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_dottedRectButton.getText())
        End Sub
    

        Public Overloads Sub dottedLineJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_dottedLineJButton.getText())
        End Sub
    

        Public Overloads Sub fillRoundRectJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_fillRoundRectJButton.getText())
        End Sub
    

        Public Overloads Sub fillRectJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_fillRectJButton.getText())
        End Sub
    

        Public Overloads Sub fillArcJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_fillArcJButton.getText())
        End Sub
    

        Public Overloads Sub imageJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_imageJButton.getText())
        End Sub
    

        Public Overloads Sub roundRectJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_roundRectJButton.getText())
        End Sub
    

        Public Overloads Sub charJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_charJButton.getText())
        End Sub
    

        Public Overloads Sub stringJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_stringJButton.getText())
        End Sub
    

        Public Overloads Sub arcJButtonMousePressed(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_arcJButton.getText())
        End Sub
    

        Public Overloads Sub rectJButtonMouseClicked(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_rectJButton.getText())
        End Sub
    

        Public Overloads Sub lineJButtonMouseClicked(ByVal evt As MouseEvent)
        ToolFactory.getInstance().setSelectedTool(Me.f_lineJButton.getText())
        End Sub
    End Class

    Public Class ToolJPanel_jAnon1
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mouseClicked(ByVal evt As MouseEvent)
                Me.jouter.lineJButtonMouseClicked(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon2
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mouseClicked(ByVal evt As MouseEvent)
                Me.jouter.rectJButtonMouseClicked(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon3
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.arcJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon4
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.stringJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon5
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.charJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon6
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.roundRectJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon7
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.imageJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon8
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.fillArcJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon9
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.fillRectJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon10
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.fillRoundRectJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon11
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.dottedLineJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon12
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.dottedRectButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon13
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.dottedArcJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon14
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.dottedFillRectJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon15
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.dottedFillArcJButtonMousePressed(evt)
        End Sub
    End Class

    Public Class ToolJPanel_jAnon16
        Inherits MouseAdapter
        Public jouter As ToolJPanel

        Public Sub New(ByVal jouter As ToolJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub mousePressed(ByVal evt As MouseEvent)
                Me.jouter.dottedFillRountRectJButtonMousePressed(evt)
        End Sub
    End Class

End Namespace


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

    Public Class ColorAtActionScriptConditionJPanel
        Inherits JPanel
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_colorAtActionScriptConditionInterface As ColorAtActionScriptConditionInterface
        Public f_blueJLabel As JLabel
        Public f_colorAtActionJButton As JButton
        Public f_colorAtActionJDialog As JDialog
        Public f_colorAtXJTextField As JTextField
        Public f_colorAtYJTextField As JTextField
        Public f_colorRangeJLabel As JLabel
        Public f_greenJLabel As JLabel
        Public f_jLabel1 As JLabel
        Public f_locationJLabel As JLabel
        Public f_maxBlueJTextField As JTextField
        Public f_maxGreenJTextField As JTextField
        Public f_maxJLabel As JLabel
        Public f_maxRedJTextField As JTextField
        Public f_minBlueJTextField As JTextField
        Public f_minGreenJTextField As JTextField
        Public f_minJLabel As JLabel
        Public f_minRedJTextField As JTextField
        Public f_okJButton As JButton
        Public f_redJLabel As JLabel
        Public f_titleJLabel As JLabel
        Public f_xJLabel As JLabel
        Public f_yJLabel As JLabel

        Private Sub jfields_ColorAtActionScriptConditionJPanel()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Sub New(ByVal colorAtActionScriptConditionInterface_ As ColorAtActionScriptConditionInterface)
            Me.jfields_ColorAtActionScriptConditionJPanel()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_CONSTRUCTOR)
        Me.initComponents()
        Me.f_colorAtActionScriptConditionInterface = colorAtActionScriptConditionInterface_
        Me.[set]()
        End Sub
    

        Public Overloads Sub [set]()
        Dim colorRangeInterface_ As ColorRangeInterface = Me.f_colorAtActionScriptConditionInterface.getColorRangeInterface()
        Me.getMinRedJTextField().setText(JInteger.toString(colorRangeInterface_.getMinRed()))
        Me.getMaxRedJTextField().setText(JInteger.toString(colorRangeInterface_.getMaxRed()))
        Me.getMinGreenJTextField().setText(JInteger.toString(colorRangeInterface_.getMinGreen()))
        Me.getMaxGreenJTextField().setText(JInteger.toString(colorRangeInterface_.getMaxGreen()))
        Me.getMinBlueJTextField().setText(JInteger.toString(colorRangeInterface_.getMinBlue()))
        Me.getMaxBlueJTextField().setText(JInteger.toString(colorRangeInterface_.getMaxBlue()))
        Me.getColorAtXJTextField().setText(JInteger.toString(Me.f_colorAtActionScriptConditionInterface.getPoint().f_x))
        Me.getColorAtYJTextField().setText(JInteger.toString(Me.f_colorAtActionScriptConditionInterface.getPoint().f_y))
        Me.f_colorAtActionScriptConditionInterface.log()
        End Sub
    

        Public Overloads Sub update()
        Dim colorRangeInterface_ As ColorRangeInterface = Me.f_colorAtActionScriptConditionInterface.getColorRangeInterface()
        colorRangeInterface_.setMinRed(JInteger.valueOf(Me.getMinRedJTextField().getText()).intValue())
        colorRangeInterface_.setMaxRed(JInteger.valueOf(Me.getMaxRedJTextField().getText()).intValue())
        colorRangeInterface_.setMinGreen(JInteger.valueOf(Me.getMinGreenJTextField().getText()).intValue())
        colorRangeInterface_.setMaxGreen(JInteger.valueOf(Me.getMaxGreenJTextField().getText()).intValue())
        colorRangeInterface_.setMinBlue(JInteger.valueOf(Me.getMinBlueJTextField().getText()).intValue())
        colorRangeInterface_.setMaxBlue(JInteger.valueOf(Me.getMaxBlueJTextField().getText()).intValue())
        Dim xString As String = Me.getColorAtXJTextField().getText()
        If (Not (StringValidationUtil.getInstance().isEmpty(xString))) AndAlso StringValidationUtil.getInstance().isNumber(xString) Then
            Me.f_colorAtActionScriptConditionInterface.getPoint().f_x = JInteger.parseInt(xString)
        End If
        Dim yString As String = Me.getColorAtYJTextField().getText()
        If (Not (StringValidationUtil.getInstance().isEmpty(yString))) AndAlso StringValidationUtil.getInstance().isNumber(yString) Then
            Me.f_colorAtActionScriptConditionInterface.getPoint().f_y = JInteger.parseInt(xString)
        End If
        Me.f_colorAtActionScriptConditionInterface.log()
        End Sub
    

        Public Overridable Overloads Function getColorAtXJTextField() As JTextField
        Return Me.f_colorAtXJTextField
        End Function
    

        Public Overridable Overloads Sub setColorAtXJTextField(ByVal colorAtXJTextField As JTextField)
        Me.f_colorAtXJTextField = colorAtXJTextField
        End Sub
    

        Public Overridable Overloads Function getColorAtYJTextField() As JTextField
        Return Me.f_colorAtYJTextField
        End Function
    

        Public Overridable Overloads Sub setColorAtYJTextField(ByVal colorAtYJTextField As JTextField)
        Me.f_colorAtYJTextField = colorAtYJTextField
        End Sub
    

        Public Overridable Overloads Function getMaxBlueJTextField() As JTextField
        Return Me.f_maxBlueJTextField
        End Function
    

        Public Overridable Overloads Sub setMaxBlueJTextField(ByVal maxBlueJTextField As JTextField)
        Me.f_maxBlueJTextField = maxBlueJTextField
        End Sub
    

        Public Overridable Overloads Function getMaxGreenJTextField() As JTextField
        Return Me.f_maxGreenJTextField
        End Function
    

        Public Overridable Overloads Sub setMaxGreenJTextField(ByVal maxGreenJTextField As JTextField)
        Me.f_maxGreenJTextField = maxGreenJTextField
        End Sub
    

        Public Overridable Overloads Function getMaxRedJTextField() As JTextField
        Return Me.f_maxRedJTextField
        End Function
    

        Public Overridable Overloads Sub setMaxRedJTextField(ByVal maxRedJTextField As JTextField)
        Me.f_maxRedJTextField = maxRedJTextField
        End Sub
    

        Public Overridable Overloads Function getMinBlueJTextField() As JTextField
        Return Me.f_minBlueJTextField
        End Function
    

        Public Overridable Overloads Sub setMinBlueJTextField(ByVal minBlueJTextField As JTextField)
        Me.f_minBlueJTextField = minBlueJTextField
        End Sub
    

        Public Overridable Overloads Function getMinGreenJTextField() As JTextField
        Return Me.f_minGreenJTextField
        End Function
    

        Public Overridable Overloads Sub setMinGreenJTextField(ByVal minGreenJTextField As JTextField)
        Me.f_minGreenJTextField = minGreenJTextField
        End Sub
    

        Public Overridable Overloads Function getMinRedJTextField() As JTextField
        Return Me.f_minRedJTextField
        End Function
    

        Public Overridable Overloads Sub setMinRedJTextField(ByVal minRedJTextField As JTextField)
        Me.f_minRedJTextField = minRedJTextField
        End Sub
    

        Public Overridable Overloads Function getYJLabel() As JLabel
        Return Me.f_yJLabel
        End Function
    

        Public Overridable Overloads Sub setYJLabel(ByVal yJLabel As JLabel)
        Me.f_yJLabel = yJLabel
        End Sub
    

        Public Overridable Overloads Function getColorAtActionJDialog() As JDialog
        Return Me.f_colorAtActionJDialog
        End Function
    

        Public Overridable Overloads Sub setColorAtActionJDialog(ByVal colorAtActionJDialog As JDialog)
        Me.f_colorAtActionJDialog = colorAtActionJDialog
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_colorAtActionJDialog = New JDialog()
        Me.f_titleJLabel = New JLabel()
        Me.f_locationJLabel = New JLabel()
        Me.f_colorAtXJTextField = New JTextField()
        Me.f_xJLabel = New JLabel()
        Me.f_yJLabel = New JLabel()
        Me.f_colorAtYJTextField = New JTextField()
        Me.f_colorRangeJLabel = New JLabel()
        Me.f_redJLabel = New JLabel()
        Me.f_minJLabel = New JLabel()
        Me.f_maxJLabel = New JLabel()
        Me.f_greenJLabel = New JLabel()
        Me.f_blueJLabel = New JLabel()
        Me.f_minRedJTextField = New JTextField()
        Me.f_maxRedJTextField = New JTextField()
        Me.f_maxGreenJTextField = New JTextField()
        Me.f_minBlueJTextField = New JTextField()
        Me.f_maxBlueJTextField = New JTextField()
        Me.f_okJButton = New JButton()
        Me.f_minGreenJTextField = New JTextField()
        Me.f_colorAtActionJButton = New JButton()
        Me.f_jLabel1 = New JLabel()
        Me.f_colorAtActionJDialog.setMinimumSize(New Dimension(350, 250))
        Me.f_titleJLabel.setText("              Color At Action Options            ")
        Me.f_locationJLabel.setText("Location:")
        Me.f_xJLabel.setText("X:")
        Me.f_yJLabel.setText("Y:")
        Me.f_colorRangeJLabel.setText("Color Range")
        Me.f_redJLabel.setText("Red:")
        Me.f_minJLabel.setText("Minimum")
        Me.f_maxJLabel.setText("Maximum")
        Me.f_greenJLabel.setText("Green:")
        Me.f_blueJLabel.setText("Blue:")
        Me.f_okJButton.setText("OK")
        Me.f_okJButton.addActionListener(New ColorAtActionScriptConditionJPanel_jAnon1(Me))
        Dim colorAtActionJDialogLayout As GroupLayout = New GroupLayout(Me.f_colorAtActionJDialog.getContentPane())
        Me.f_colorAtActionJDialog.getContentPane().setLayout(colorAtActionJDialogLayout)
        colorAtActionJDialogLayout.setHorizontalGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(colorAtActionJDialogLayout.createSequentialGroup().addContainerGap().addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(colorAtActionJDialogLayout.createSequentialGroup().addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_TRAILING).addComponent(Me.f_okJButton).addGroup(colorAtActionJDialogLayout.createSequentialGroup().addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING, False).addGroup(colorAtActionJDialogLayout.createSequentialGroup().addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_blueJLabel).addComponent(Me.f_greenJLabel).addComponent(Me.f_redJLabel).addComponent(Me.f_colorRangeJLabel)).addGap(29, 29, 29)).addGroup(GroupLayout.f_Alignment.f_TRAILING, colorAtActionJDialogLayout.createSequentialGroup().addComponent(Me.f_locationJLabel).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addComponent(Me.f_xJLabel).addGap(18, 18, 18))).addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_minBlueJTextField, GroupLayout.f_DEFAULT_SIZE, 40, JShort.f_MAX_VALUE).addComponent(Me.f_minGreenJTextField, GroupLayout.f_DEFAULT_SIZE, 40, JShort.f_MAX_VALUE).addComponent(Me.f_minJLabel, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addComponent(Me.f_minRedJTextField, GroupLayout.f_DEFAULT_SIZE, 40, JShort.f_MAX_VALUE).addComponent(Me.f_colorAtXJTextField, GroupLayout.f_DEFAULT_SIZE, 40, JShort.f_MAX_VALUE)).addGap(16, 16, 16))).addGap(6, 6, 6).addComponent(Me.f_yJLabel).addGap(24, 24, 24).addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_TRAILING).addComponent(Me.f_maxJLabel, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_DEFAULT_SIZE, JShort.f_MAX_VALUE).addGroup(GroupLayout.f_Alignment.f_LEADING, colorAtActionJDialogLayout.createSequentialGroup().addGap(1, 1, 1).addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING, False).addComponent(Me.f_maxBlueJTextField, GroupLayout.f_Alignment.f_TRAILING).addComponent(Me.f_maxRedJTextField, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_DEFAULT_SIZE, 43, JShort.f_MAX_VALUE).addComponent(Me.f_maxGreenJTextField, GroupLayout.f_Alignment.f_TRAILING, GroupLayout.f_PREFERRED_SIZE, 43, GroupLayout.f_PREFERRED_SIZE))).addComponent(Me.f_colorAtYJTextField, GroupLayout.f_Alignment.f_LEADING, GroupLayout.f_DEFAULT_SIZE, 44, JShort.f_MAX_VALUE)).addGap(22, 22, 22)).addGroup(GroupLayout.f_Alignment.f_TRAILING, colorAtActionJDialogLayout.createSequentialGroup().addComponent(Me.f_titleJLabel).addGap(33, 33, 33)))))
        colorAtActionJDialogLayout.setVerticalGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(colorAtActionJDialogLayout.createSequentialGroup().addContainerGap().addComponent(Me.f_titleJLabel).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(colorAtActionJDialogLayout.createSequentialGroup().addGap(15, 15, 15).addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_xJLabel).addComponent(Me.f_locationJLabel).addComponent(Me.f_colorAtXJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_yJLabel)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_minJLabel).addComponent(Me.f_colorRangeJLabel)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_minRedJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_redJLabel)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_greenJLabel).addComponent(Me.f_minGreenJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(colorAtActionJDialogLayout.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_blueJLabel).addComponent(Me.f_minBlueJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 17, JShort.f_MAX_VALUE).addComponent(Me.f_okJButton)).addGroup(colorAtActionJDialogLayout.createSequentialGroup().addGap(14, 14, 14).addComponent(Me.f_colorAtYJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_maxJLabel).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_maxRedJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_maxGreenJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addComponent(Me.f_maxBlueJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE))).addContainerGap()))
        Me.setPreferredSize(New Dimension(100, 0))
        Me.f_colorAtActionJButton.setText("Edit")
        Me.f_colorAtActionJButton.addActionListener(New ColorAtActionScriptConditionJPanel_jAnon2(Me))
        Me.f_jLabel1.setText("Color At:")
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addComponent(Me.f_jLabel1).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED, 15, JShort.f_MAX_VALUE).addComponent(Me.f_colorAtActionJButton)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel1).addComponent(Me.f_colorAtActionJButton)))
        End Sub
    

        Public Overloads Sub okJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.update()
        Me.getColorAtActionJDialog().setVisible(False)
        End Sub
    

        Public Overloads Sub colorAtActionJButtonActionPerformed(ByVal evt As ActionEvent)
        Me.getColorAtActionJDialog().setVisible(True)
        End Sub
    End Class

    Public Class ColorAtActionScriptConditionJPanel_jAnon1
        Inherits ActionListener
        Public jouter As ColorAtActionScriptConditionJPanel

        Public Sub New(ByVal jouter As ColorAtActionScriptConditionJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.okJButtonActionPerformed(evt)
        End Sub
    End Class

    Public Class ColorAtActionScriptConditionJPanel_jAnon2
        Inherits ActionListener
        Public jouter As ColorAtActionScriptConditionJPanel

        Public Sub New(ByVal jouter As ColorAtActionScriptConditionJPanel)
            MyBase.New()
            Me.jouter = jouter
        End Sub

        Public Overloads Sub actionPerformed(ByVal evt As ActionEvent)
                Me.jouter.colorAtActionJButtonActionPerformed(evt)
        End Sub
    End Class

End Namespace


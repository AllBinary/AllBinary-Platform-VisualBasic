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

    Public Class ImageAnalysisResultsJPanel
        Inherits JPanel
        Public f_avgBlueJTextField As JTextField
        Public f_avgGreenJTextField As JTextField
        Public f_avgRedJTextField As JTextField
        Public f_jComboBox1 As JComboBox
        Public f_jLabel1 As JLabel
        Public f_jLabel10 As JLabel
        Public f_jLabel11 As JLabel
        Public f_jLabel12 As JLabel
        Public f_jLabel13 As JLabel
        Public f_jLabel2 As JLabel
        Public f_jLabel3 As JLabel
        Public f_jLabel4 As JLabel
        Public f_jLabel5 As JLabel
        Public f_jLabel6 As JLabel
        Public f_jLabel7 As JLabel
        Public f_jLabel8 As JLabel
        Public f_jLabel9 As JLabel
        Public f_matchingPixelsJTextField As JTextField
        Public f_maxBlueJTextField As JTextField
        Public f_maxGreenJTextField As JTextField
        Public f_maxRedJTextField As JTextField
        Public f_minBlueJTextField As JTextField
        Public f_minGreenJTextField As JTextField
        Public f_minRedJTextField As JTextField
        Public f_percentMatchingJTextField As JTextField
        Public f_totalPixelsJTextField As JTextField
    

        Public Sub New(ByVal imageAnalysisResultsArray As ImageAnalysisResults())
        Me.initComponents()
        Dim imageAnalysisResults_ As ImageAnalysisResults = imageAnalysisResultsArray(0)
        Me.updateImageColorRangeResults(imageAnalysisResults_)
        End Sub
    

        Public Overloads Sub initComponents()
        Me.f_jLabel1 = New JLabel()
        Me.f_jLabel2 = New JLabel()
        Me.f_jLabel3 = New JLabel()
        Me.f_percentMatchingJTextField = New JTextField()
        Me.f_totalPixelsJTextField = New JTextField()
        Me.f_matchingPixelsJTextField = New JTextField()
        Me.f_jComboBox1 = New JComboBox()
        Me.f_jLabel4 = New JLabel()
        Me.f_jLabel5 = New JLabel()
        Me.f_jLabel6 = New JLabel()
        Me.f_jLabel7 = New JLabel()
        Me.f_avgRedJTextField = New JTextField()
        Me.f_avgGreenJTextField = New JTextField()
        Me.f_avgBlueJTextField = New JTextField()
        Me.f_minGreenJTextField = New JTextField()
        Me.f_jLabel8 = New JLabel()
        Me.f_jLabel9 = New JLabel()
        Me.f_jLabel10 = New JLabel()
        Me.f_minRedJTextField = New JTextField()
        Me.f_minBlueJTextField = New JTextField()
        Me.f_jLabel11 = New JLabel()
        Me.f_jLabel12 = New JLabel()
        Me.f_jLabel13 = New JLabel()
        Me.f_maxRedJTextField = New JTextField()
        Me.f_maxGreenJTextField = New JTextField()
        Me.f_maxBlueJTextField = New JTextField()
        Me.f_jLabel1.setText("Matching Pixels:")
        Me.f_jLabel2.setText("Total Pixels:")
        Me.f_jLabel3.setText("Percent Matching:")
        Me.f_percentMatchingJTextField.setEditable(False)
        Me.f_totalPixelsJTextField.setEditable(False)
        Me.f_matchingPixelsJTextField.setEditable(False)
        Me.f_jComboBox1.setModel(New DefaultComboBoxModel(New String() {CommonPhoneStrings.getInstance().f_ONE}))
        Me.f_jComboBox1.setEnabled(False)
        Me.f_jLabel4.setText("Image:")
        Me.f_jLabel5.setText("Average Red:")
        Me.f_jLabel6.setText("Average Green:")
        Me.f_jLabel7.setText("Average Blue:")
        Me.f_avgRedJTextField.setEditable(False)
        Me.f_avgGreenJTextField.setEditable(False)
        Me.f_avgBlueJTextField.setEditable(False)
        Me.f_minGreenJTextField.setEditable(False)
        Me.f_jLabel8.setText("Min Red:")
        Me.f_jLabel9.setText("Min Green:")
        Me.f_jLabel10.setText("Min Blue:")
        Me.f_minRedJTextField.setEditable(False)
        Me.f_minBlueJTextField.setEditable(False)
        Me.f_jLabel11.setText("Max Red:")
        Me.f_jLabel12.setText("Max Green:")
        Me.f_jLabel13.setText("Max Blue:")
        Me.f_maxRedJTextField.setEditable(False)
        Me.f_maxGreenJTextField.setEditable(False)
        Me.f_maxBlueJTextField.setEditable(False)
        Dim layout_ As GroupLayout = New GroupLayout(Me)
        Me.setLayout(layout_)
        layout_.setHorizontalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addContainerGap().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_jLabel3).addComponent(Me.f_jLabel2).addComponent(Me.f_jLabel1).addComponent(Me.f_jLabel5).addComponent(Me.f_jLabel6).addComponent(Me.f_jLabel7).addComponent(Me.f_jLabel4)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_jComboBox1, GroupLayout.f_PREFERRED_SIZE, 81, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_avgBlueJTextField, GroupLayout.f_DEFAULT_SIZE, 81, JShort.f_MAX_VALUE).addComponent(Me.f_avgGreenJTextField, GroupLayout.f_DEFAULT_SIZE, 81, JShort.f_MAX_VALUE).addComponent(Me.f_avgRedJTextField, GroupLayout.f_DEFAULT_SIZE, 81, JShort.f_MAX_VALUE).addComponent(Me.f_totalPixelsJTextField, GroupLayout.f_DEFAULT_SIZE, 81, JShort.f_MAX_VALUE).addComponent(Me.f_percentMatchingJTextField, GroupLayout.f_DEFAULT_SIZE, 81, JShort.f_MAX_VALUE).addComponent(Me.f_matchingPixelsJTextField, GroupLayout.f_DEFAULT_SIZE, 81, JShort.f_MAX_VALUE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_jLabel12).addComponent(Me.f_jLabel13).addComponent(Me.f_jLabel8).addComponent(Me.f_jLabel9).addComponent(Me.f_jLabel10).addComponent(Me.f_jLabel11)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addComponent(Me.f_minRedJTextField, GroupLayout.f_PREFERRED_SIZE, 82, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_maxGreenJTextField, GroupLayout.f_PREFERRED_SIZE, 82, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_minGreenJTextField, GroupLayout.f_PREFERRED_SIZE, 82, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_minBlueJTextField, GroupLayout.f_PREFERRED_SIZE, 82, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_maxRedJTextField, GroupLayout.f_PREFERRED_SIZE, 82, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_maxBlueJTextField, GroupLayout.f_PREFERRED_SIZE, 82, GroupLayout.f_PREFERRED_SIZE)).addContainerGap(18, JShort.f_MAX_VALUE)))
        layout_.setVerticalGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_LEADING).addGroup(layout_.createSequentialGroup().addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel4).addComponent(Me.f_jComboBox1, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel1).addComponent(Me.f_matchingPixelsJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_jLabel8).addComponent(Me.f_minRedJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel2).addComponent(Me.f_totalPixelsJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_jLabel9).addComponent(Me.f_minGreenJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel3).addComponent(Me.f_percentMatchingJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_jLabel10).addComponent(Me.f_minBlueJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel5).addComponent(Me.f_avgRedJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_jLabel11).addComponent(Me.f_maxRedJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel6).addComponent(Me.f_avgGreenJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_maxGreenJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_jLabel12)).addPreferredGap(LayoutStyle.f_ComponentPlacement.f_RELATED).addGroup(layout_.createParallelGroup(GroupLayout.f_Alignment.f_BASELINE).addComponent(Me.f_jLabel7).addComponent(Me.f_avgBlueJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE).addComponent(Me.f_jLabel13).addComponent(Me.f_maxBlueJTextField, GroupLayout.f_PREFERRED_SIZE, GroupLayout.f_DEFAULT_SIZE, GroupLayout.f_PREFERRED_SIZE))))
        End Sub
    

        Public Overloads Sub updateImageColorRangeResults(ByVal imageAnalysisResults_ As ImageAnalysisResults)
        Dim imageColorRangeResults_ As ImageColorRangeResults = imageAnalysisResults_.getImageColorRangeResults()
        Me.f_matchingPixelsJTextField.setText(JR.toString(JR.boxLong(imageColorRangeResults_.getMatchingPixelsChecked())))
        Me.f_totalPixelsJTextField.setText(JR.toString(JR.boxLong(imageColorRangeResults_.getTotalPixelsChecked())))
        Me.f_percentMatchingJTextField.setText(JR.toString(JR.boxFloat(imageColorRangeResults_.getPercent())))
        Dim imageColorResults_ As ImageColorResults = imageAnalysisResults_.getImageColorResults()
        Me.f_avgRedJTextField.setText(JR.toString(JR.boxFloat(imageColorResults_.getColorAverage().getAvgRed())))
        Me.f_avgGreenJTextField.setText(JR.toString(JR.boxFloat(imageColorResults_.getColorAverage().getAvgGreen())))
        Me.f_avgBlueJTextField.setText(JR.toString(JR.boxFloat(imageColorResults_.getColorAverage().getAvgBlue())))
        Me.f_minRedJTextField.setText(JR.toString(JR.boxLong(imageColorResults_.getColorRange().getMinRed())))
        Me.f_minGreenJTextField.setText(JR.toString(JR.boxLong(imageColorResults_.getColorRange().getMinGreen())))
        Me.f_minBlueJTextField.setText(JR.toString(JR.boxLong(imageColorResults_.getColorRange().getMinBlue())))
        Me.f_maxRedJTextField.setText(JR.toString(JR.boxLong(imageColorResults_.getColorRange().getMaxRed())))
        Me.f_maxGreenJTextField.setText(JR.toString(JR.boxLong(imageColorResults_.getColorRange().getMaxGreen())))
        Me.f_maxBlueJTextField.setText(JR.toString(JR.boxLong(imageColorResults_.getColorRange().getMaxBlue())))
        End Sub
    End Class

End Namespace


' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2006 AllBinary 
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

    Public Class BuildingInfoHudPaintable
        Inherits SelectionHudPaintable
        Public f_logUtil As LogUtil
        Public f_HEALTH As String
        Public f_productivityHud As NumberStringHud
        Public f_efficiencyHud As NumberStringHud
        Public f_healthHud As NumberStringHud
        Public f_maxHealthHud As NumberStringHud
        Public f_rtsLayer As PathFindingLayerInterface
        Public f_currentHealth As Integer
        Public Shared f_instance As BuildingInfoHudPaintable

        Shared Sub New()
            BuildingInfoHudPaintable.f_instance = New BuildingInfoHudPaintable()
        End Sub

        Private Sub jfields_BuildingInfoHudPaintable()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_HEALTH = "Health:"
            Me.f_rtsLayer = NullPathFindingLayer.f_NULL_PATH_FINDING_LAYER
            Me.f_currentHealth = 0
        End Sub
    

        Public Shared Overloads Function getInstance() As BuildingInfoHudPaintable
        Return BuildingInfoHudPaintable.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_BuildingInfoHudPaintable()
        Dim numberStringHudFactory_ As NumberStringHudFactory = NumberStringHudFactory.getInstance()
        Dim productivityHud As NumberStringHud = numberStringHudFactory_.f_NULL_NUMBER_STRING_HUD
        Dim efficiencyHud As NumberStringHud = numberStringHudFactory_.f_NULL_NUMBER_STRING_HUD
        Dim healthHud As NumberStringHud = numberStringHudFactory_.f_NULL_NUMBER_STRING_HUD
        Dim maxHealthHud As NumberStringHud = numberStringHudFactory_.f_NULL_NUMBER_STRING_HUD
        Try
            Dim basicHudFactory_ As BasicHudFactory = BasicHudFactory.getInstance()
            Dim basicColor_ As BasicColor = Me.getBasicColorP()
            Dim textX As Integer = Me.f_textX
            Dim y As Integer = Me.f_y
            productivityHud = New BuildingNumberHud("Productivity:", 999, basicHudFactory_, basicColor_, textX, y, 1, 0, True)
            efficiencyHud = New BuildingNumberHud("Efficiency:", 999, basicHudFactory_, basicColor_, textX, y, 2, 0, False)
            healthHud = New BuildingNumberHud(Me.f_HEALTH, 99999, basicHudFactory_, basicColor_, textX, y, 3, 0, True)
            maxHealthHud = New BuildingNumberHud("/ ", 99999, basicHudFactory_, basicColor_, textX, y, 3, JString.length(Me.f_HEALTH) + 1, False)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, Me, commonStrings_.f_CONSTRUCTOR, e)
            Else
                Throw
            End If
        End Try
        Me.f_productivityHud = productivityHud
        Me.f_efficiencyHud = efficiencyHud
        Me.f_healthHud = healthHud
        Me.f_maxHealthHud = maxHealthHud
        End Sub
    

        Public Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
        Dim font_ As Font = graphics_.getFont()
        Dim totalLength As Integer = JString.length(Me.f_HEALTH) + MathUtil.getInstance().getTotalDigits(Me.f_currentHealth)
        Me.f_maxHealthHud.setX(Me.f_textX + MyFontProcessor.defaultStringWidth(font_, totalLength))
        Me.f_myFontProcessor = MyFontProcessor.getInstance()
        End Sub
    

        Public Overloads Overrides Sub setBasicColorP(ByVal basicColor_ As BasicColor)
        MyBase.setBasicColorP(basicColor_)
        Me.f_productivityHud.setBasicColorP(basicColor_)
        Me.f_efficiencyHud.setBasicColorP(basicColor_)
        Me.f_healthHud.setBasicColorP(basicColor_)
        Me.f_maxHealthHud.setBasicColorP(basicColor_)
        End Sub
    

        Public Overloads Overrides Sub paint(ByVal graphics_ As Graphics)
        MyBase.paint(graphics_)
        Me.f_myFontProcessor.process(graphics_)
        Me.f_productivityHud.paint(graphics_)
        Me.f_efficiencyHud.paint(graphics_)
        Me.f_healthHud.paint(graphics_)
        Me.f_maxHealthHud.paint(graphics_)
        Me.getAnimationInterface().paintXY(graphics_, Me.f_imageX, Me.f_y)
        End Sub
    

        Public Overloads Overrides Sub updateSelectionInfo()
        Dim buildingLayer_ As BuildingLayer = CType(Me.f_rtsLayer, BuildingLayer)
        Me.setName(buildingLayer_.getName())
        Me.setAnimationInterface(buildingLayer_.getVerticleBuildAnimationInterface())
        Me.f_productivityHud.[set](buildingLayer_.getProductivity())
        Me.f_efficiencyHud.[set](buildingLayer_.getEfficiency() \ 100)
        Me.f_currentHealth = buildingLayer_.getHealthInterface().getHealth()
        Me.f_healthHud.[set](Me.f_currentHealth)
        Me.f_myFontProcessor = Me.f_updateMyFontProcessor
        Me.f_maxHealthHud.[set](buildingLayer_.getHealthInterface().getMaxHealth())
        End Sub
    

        Public Overridable Overloads Sub setRtsLayer(ByVal rtsLayer_ As PathFindingLayerInterface)
        Me.f_rtsLayer = rtsLayer_
        End Sub
    End Class

    Public Class BuildingNumberHud
        Inherits NumberStringHud
        Public f_baseTextX As Integer
        Public f_baseY As Integer
        Public f_row As Integer
        Public f_prefixLength As Integer
        Public f_positionBeforeMeasurement As Boolean
        

        Public Sub New(ByVal label As String, ByVal maximum As Integer, ByVal basicHudFactory_ As BasicHudFactory, ByVal basicColor_ As BasicColor, ByVal baseTextX As Integer, ByVal baseY As Integer, ByVal row As Integer, ByVal prefixLength As Integer, ByVal positionBeforeMeasurement As Boolean)
            MyBase.New(label, maximum, basicHudFactory_.f_ABSOLUTE, basicHudFactory_.f_HORIZONTAL, 0, basicColor_)
            
            Me.f_baseTextX = baseTextX
            Me.f_baseY = baseY
            Me.f_row = row
            Me.f_prefixLength = prefixLength
            Me.f_positionBeforeMeasurement = positionBeforeMeasurement
        End Sub
        

        Public NotOverridable Overloads Overrides Sub updateMeasurement(ByVal graphics_ As Graphics)
            If Not (Me.f_positionBeforeMeasurement) Then
                MyBase.updateMeasurement(graphics_)
            End If
            Dim font_ As Font = graphics_.getFont()
            Me.f_updateMaxWidth = Me.f_baseTextX + (Me.f_prefixLength * font_.getHeight())
            Me.f_updateMaxHeight = Me.f_baseY + (Me.f_row * font_.getHeight())
            If Me.f_positionBeforeMeasurement Then
                MyBase.updateMeasurement(graphics_)
            End If
        End Sub
    End Class

End Namespace


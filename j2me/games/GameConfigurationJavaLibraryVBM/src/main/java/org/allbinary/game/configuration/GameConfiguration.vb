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

    Public Class GameConfiguration
        Public f_name As String
        Public f_defaultValue As Object
        Public f_value As Object
        Public f_minValue As Object
        Public f_maxValue As Object
        Public f_modifiable As Object
        Public Shared f_MIN_VALUE As Object

        Shared Sub New()
            GameConfiguration.f_MIN_VALUE = JR.boxInteger(JInteger.f_MIN_VALUE)
        End Sub

        Private Sub jfields_GameConfiguration()
            Me.f_name = StringUtil.getInstance().f_EMPTY_STRING
            Me.f_defaultValue = SmallIntegerSingletonFactory.getInstance().getAt(0)
            Me.f_value = GameConfiguration.f_MIN_VALUE
            Me.f_minValue = Me.f_defaultValue
            Me.f_maxValue = Me.f_defaultValue
            Me.f_modifiable = BooleanFactory.getInstance().f_TRUE
        End Sub
    

        Public Sub New(ByVal name As String, ByVal defaultValue As Object, ByVal minValue As Object, ByVal maxValue As Object)
            Me.jfields_GameConfiguration()
        Me.setName(name)
        Me.setDefaultValue(defaultValue)
        Me.f_value = Me.getDefaultValue()
        Me.setMinValue(minValue)
        Me.setMaxValue(maxValue)
        GameConfigurationSingleton.getInstance().getHashtable().put(Me.getName(), Me)
        End Sub
    

        Public Overridable Overloads Sub setValue(ByVal value As Object)
        If Not JR.same(Me.f_value, value) Then
            Dim oldValue As Object = Me.f_value
            Me.f_value = value
            GameFeatureEventHandler.getInstance().fireEvent(New GameFeatureEvent(Me, JR.toString(New StringMaker().append(Me.f_name).append(" value: from: ").appendint(JR.intValue(oldValue)).append(" to ").appendint(JR.intValue(Me.f_value)))))
        End If
        End Sub
    

        Public Overridable Overloads Function getValue() As Object
        Return Me.f_value
        End Function
    

        Public Overridable Overloads Sub setMaxValue(ByVal maxValue As Object)
        Me.f_maxValue = maxValue
        End Sub
    

        Public Overridable Overloads Function getMaxValue() As Object
        Return Me.f_maxValue
        End Function
    

        Public Overridable Overloads Sub setMinValue(ByVal minValue As Object)
        Me.f_minValue = minValue
        End Sub
    

        Public Overridable Overloads Function getMinValue() As Object
        Return Me.f_minValue
        End Function
    

        Public Overridable Overloads Sub setName(ByVal name As String)
        Me.f_name = name
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Sub setDefaultValue(ByVal defaultValue As Object)
        Me.f_defaultValue = defaultValue
        End Sub
    

        Public Overridable Overloads Function getDefaultValue() As Object
        Return Me.f_defaultValue
        End Function
    

        Public Overridable Overloads Sub setDefault()
        Me.setValue(Me.getDefaultValue())
        End Sub
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("Name: ")
        stringBuffer.append(Me.f_name)
        stringBuffer.append(" Min: ")
        stringBuffer.appendint(JR.intValue(Me.getMinValue()))
        stringBuffer.append(" Max: ")
        stringBuffer.appendint(JR.intValue(Me.getMaxValue()))
        stringBuffer.append(" Value: ")
        stringBuffer.appendint(JR.intValue(Me.getValue()))
        stringBuffer.append(" Default: ")
        stringBuffer.appendint(JR.intValue(Me.getDefaultValue()))
        stringBuffer.append(" Modifiable: ")
        stringBuffer.appendboolean(JR.booleanValue(Me.isModifiable()))
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overridable Overloads Sub setModifiable(ByVal modifiable As Object)
        Me.f_modifiable = modifiable
        End Sub
    

        Public Overridable Overloads Function isModifiable() As Object
        Return Me.f_modifiable
        End Function
    End Class

End Namespace


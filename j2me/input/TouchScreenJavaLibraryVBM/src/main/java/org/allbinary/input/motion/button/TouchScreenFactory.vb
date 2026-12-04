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

    Public Class TouchScreenFactory
        Public f_logUtil As LogUtil
        Public f_touch As Boolean
        Public f_multiTouch As Boolean
        Public f_multiTouchDistinct As Boolean
        Public f_touchScreenType As TouchScreenType
        Public Shared f_SINGLETON As TouchScreenFactory

        Shared Sub New()
            TouchScreenFactory.f_SINGLETON = New TouchScreenFactory()
        End Sub

        Private Sub jfields_TouchScreenFactory()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_touchScreenType = TouchScreenTypesFactory.getInstance().f_NOTOUCH
        End Sub
    

        Public Sub New()
            Me.jfields_TouchScreenFactory()
        Try
            Me.setTouch(True)
            Me.setMultiTouch(False)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
            Me.f_logUtil.put(commonStrings_.f_EXCEPTION, TouchScreenFactory.f_SINGLETON, commonStrings_.f_GET_INSTANCE, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Shared Overloads Function getInstance() As TouchScreenFactory
        Return TouchScreenFactory.f_SINGLETON
        End Function
    

        Public Overridable Overloads Sub setMultiTouch(ByVal multiTouch As Boolean)
        Me.f_multiTouch = multiTouch
        End Sub
    

        Public Overridable Overloads Function isMultiTouch() As Boolean
        Return Me.f_multiTouch
        End Function
    

        Public Overridable Overloads Sub setTouch(ByVal touch As Boolean)
        Me.f_touch = touch
        End Sub
    

        Public Overridable Overloads Function isTouch() As Boolean
        Return Me.f_touch
        End Function
    

        Public Overridable Overloads Sub setMultiTouchDistinct(ByVal multiTouchDistinct As Boolean)
        Me.f_multiTouchDistinct = multiTouchDistinct
        End Sub
    

        Public Overridable Overloads Function isMultiTouchDistinct() As Boolean
        Return Me.f_multiTouchDistinct
        End Function
    

        Public Overridable Overloads Sub setTouchScreenType(ByVal touchScreenType_ As TouchScreenType)
        Me.f_touchScreenType = touchScreenType_
        End Sub
    

        Public Overridable Overloads Function getTouchScreenType() As TouchScreenType
        Return Me.f_touchScreenType
        End Function
    

        Public Overrides Function ToString() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append("TouchScreen: ")
        stringBuffer.appendboolean(Me.isTouch())
        stringBuffer.append(" MultiTouch: ")
        stringBuffer.appendboolean(Me.isMultiTouch())
        stringBuffer.append(" Distinct MultiTouch: ")
        stringBuffer.appendboolean(Me.isMultiTouchDistinct())
        stringBuffer.append(" TouchScreenType: ")
        stringBuffer.append(StringUtil.getInstance().toString(Me.getTouchScreenType()))
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace


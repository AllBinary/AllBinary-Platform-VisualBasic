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

    Public Class AllBinaryMidlet
        Inherits MIDlet
        Implements CommandListener
        Public f_logUtil As LogUtil
        Public f_commonStrings As CommonStrings
        Public f_SET_DISPLAY As String
        Public f_SETTING_ As String
        Public f__DISPLAY_ As String
        Public f_SETTING_NO_TITLE As String
        Public f_hashtable As ABHashtable
        Public f_midletDestroyed As Boolean
        Public Shared f_NULL_ALLBINARY_MIDLET As Object

        Shared Sub New()
            AllBinaryMidlet.f_NULL_ALLBINARY_MIDLET = NullUtil.getInstance().f_NULL_OBJECT
        End Sub

        Private Sub jfields_AllBinaryMidlet()
            Me.f_logUtil = LogUtil.getInstance()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_SET_DISPLAY = "setDisplay"
            Me.f_SETTING_ = "Setting: "
            Me.f__DISPLAY_ = " Display: "
            Me.f_SETTING_NO_TITLE = "Setting: No Title, Display: "
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Shared Overloads Function getNullInstance() As AllBinaryMidlet
        If JR.same(AllBinaryMidlet.f_NULL_ALLBINARY_MIDLET, NullUtil.getInstance().f_NULL_OBJECT) Then
            AllBinaryMidlet.f_NULL_ALLBINARY_MIDLET = New AllBinaryMidlet()
        End If
        Return CType(AllBinaryMidlet.f_NULL_ALLBINARY_MIDLET, AllBinaryMidlet)
        End Function
    

        Public Sub New()
            Me.jfields_AllBinaryMidlet()
        Me.f_logUtil.putF(Me.f_commonStrings.f_CONSTRUCTOR, Me, "AllBinaryMidlet::AllBinaryMidlet")
        End Sub
    

        Public Overridable Overloads Sub setDisplay(ByVal newDisplay As Displayable)
        Dim title As String = StringUtil.getInstance().f_EMPTY_STRING
        If Not JR.same(newDisplay, NullCanvas.f_NULL_CANVAS) Then
            title = newDisplay.getTitle()
            Me.f_logUtil.putF(JR.toString(New StringMaker().append(Me.f_SETTING_).append(title).append(Me.f__DISPLAY_).append(StringUtil.getInstance().toString(newDisplay))), Me, Me.f_SET_DISPLAY)
        End If
        Dim display_ As Display = Me.getDisplay()
        display_.setCurrent(newDisplay)
        End Sub
    

        Public Overridable Overloads Function getDisplay() As Display
        Return Display.getDisplay(Me)
        End Function
    

        Public Overridable Overloads Function getCurrentDisplayable() As Displayable
        Return Display.getDisplay(Me).getCurrent()
        End Function
    

        Public Overridable Overloads Sub setDestroyed(ByVal destroyed As Boolean)
        Me.f_midletDestroyed = destroyed
        End Sub
    

        Public Overridable Overloads Function isDestroyed() As Boolean
        Return Me.f_midletDestroyed
        End Function
    

        Public Overloads Overrides Sub startApp()
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overloads Overrides Sub pauseApp()
        ForcedLogUtil.log(EventStrings.getInstance().f_PERFORMANCE_MESSAGE, Me)
        End Sub
    

        Public Overridable Overloads Sub destroyAppInRunnable(ByVal unconditional As Boolean, ByVal isProgress As Boolean)
        End Sub
    

        Public Overloads Overrides Sub destroyApp(ByVal unconditional As Boolean)
        Dim METHOD_NAME As String = "AllBinaryMidlet::destroyApp"
        Try
            Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, METHOD_NAME)
            PreLogUtil.put(Memory.getInfo(), Me, METHOD_NAME)
            Me.setDestroyed(True)
        Catch jex1 As System.Exception
            Dim jt1 As Object = JR.throwable(jex1)
            If TypeOf jt1 Is JException Then
                Dim e As JException = jt1
            Me.f_logUtil.put(Me.f_commonStrings.f_EXCEPTION, Me, METHOD_NAME, e)
            Else
                Throw
            End If
        End Try
        End Sub
    

        Public Overridable Overloads Sub setStartStateHashtable(ByVal hashtable_ As ABHashtable)
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START_LABEL).append(StringUtil.getInstance().toString(hashtable_))), Me, "setStartStateHashtable")
        Me.f_hashtable = hashtable_
        End Sub
    

        Public Overridable Overloads Function getStartStateHashtable() As ABHashtable
        Me.f_logUtil.putF(JR.toString(New StringMaker().append(CommonLabels.getInstance().f_START_LABEL).append(StringUtil.getInstance().toString(Me.f_hashtable))), Me, "getStartStateHashtable")
        Return Me.f_hashtable
        End Function
    

        Public Overridable Overloads Function getCurrentStateHashtable() As ABHashtable
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, "getStateHashtable")
        Return StdUtil.getInstance().f_NULL_TABLE
        End Function
    

        Public Overridable Overloads Sub commandAction(ByVal command_ As Command, ByVal displayable_ As Displayable)
        End Sub

        Private Sub jimpl_CommandListener_commandAction_1(ByVal jp0 As Command, ByVal jp1 As Displayable) Implements CommandListener.commandAction
            Me.commandAction(jp0, jp1)
        End Sub
    End Class

End Namespace


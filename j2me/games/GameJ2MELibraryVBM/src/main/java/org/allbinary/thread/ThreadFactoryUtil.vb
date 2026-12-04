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

    Public Class ThreadFactoryUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As ThreadFactoryUtil

        Shared Sub New()
            ThreadFactoryUtil.f_instance = New ThreadFactoryUtil()
        End Sub

        Public Sub New()
            Me.jfields_ThreadFactoryUtil()
        End Sub

        Private Sub jfields_ThreadFactoryUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As ThreadFactoryUtil
        Return ThreadFactoryUtil.f_instance
        End Function
    

        Public Overridable Overloads Function getInstanceGameCanvasRunnable(ByVal runnable_ As GameCanvasRunnableInterface) As Thread
        Return Me.getInstanceType(runnable_, runnable_.[getType]())
        End Function
    

        Public Overridable Overloads Function getInstanceForRunnable(ByVal runnable_ As ABRunnable) As Thread
        Return Me.getInstanceType(runnable_, runnable_.[getType]())
        End Function
    

        Public Overloads Function getInstanceType(ByVal runnable_ As Runnable, ByVal type As Integer) As Thread
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        If J2MEUtil.isHTML() Then
            If (type = DemoCanvas.f_TYPE) OrElse (type = AllBinaryGameCanvas.f_TYPE) Then
                Dim demoGameSingleThreadStartRunnable As RunnableCanvasSingleThreadStartRunnable = New RunnableCanvasSingleThreadStartRunnable(CType(runnable_, RunnableCanvas))
                PreLogUtil.put(JR.toString(New StringMaker().append("Using Pseudo Thread for DemoCanvas/AllBinaryGameCanvas under PlayN/HTML5: ").append(StringUtil.getInstance().toString(runnable_))), Me, commonStrings_.f_CONSTRUCTOR)
                Dim primaryThreadPool_ As ThreadPool = PrimaryThreadPool.getInstance()
                primaryThreadPool_.runTask(demoGameSingleThreadStartRunnable)
            Else
                PreLogUtil.put(JR.toString(New StringMaker().append("Using Pseudo Thread for Runnable under PlayN/HTML5: ").append(StringUtil.getInstance().toString(runnable_))), Me, commonStrings_.f_CONSTRUCTOR)
                Dim primaryThreadPool_ As ThreadPool = PrimaryThreadPool.getInstance()
                primaryThreadPool_.runTask(runnable_)
            End If
        End If
        Dim thread_ As Thread = New Thread(runnable_, JR.toString(runnable_))
        Me.f_logUtil.putF(JR.toString(thread_), Me, commonStrings_.f_CONSTRUCTOR)
        Return thread_
        End Function
    

        Public Overridable Overloads Sub start(ByVal thread_ As Thread)
        thread_.start()
        End Sub
    End Class

End Namespace


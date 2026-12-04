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

    Public Class OSGIServiceUtil
        Public f_logUtil As LogUtil
        Public Shared f_instance As OSGIServiceUtil

        Shared Sub New()
            OSGIServiceUtil.f_instance = New OSGIServiceUtil()
        End Sub

        Private Sub jfields_OSGIServiceUtil()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Shared Overloads Function getInstance() As OSGIServiceUtil
        Return OSGIServiceUtil.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_OSGIServiceUtil()
        End Sub
    

        Public Overridable Overloads Function getServicesObjectVector(ByVal bundleContext_ As BundleContext, ByVal serviceReferences As ServiceReference()) As BasicArrayList
        Dim vector_ As BasicArrayList = New BasicArrayListD()
        If serviceReferences IsNot Nothing Then
            Dim size As Integer = serviceReferences.Length
            Me.f_logUtil.putF("Service References: " & JR.str(size), Me, "getServicesObjectVector")
            If True Then
            Dim index As Integer = 0
            Do While index < size
                Dim serviceReference_ As ServiceReference = serviceReferences(index)
                If serviceReference_ IsNot Nothing Then
                    Dim osgiServiceInterface_ As OSGIServiceInterface = CType(bundleContext_.getService(serviceReference_), OSGIServiceInterface)
                    If osgiServiceInterface_ Is Nothing Then
                        Throw JR.toThrow(New JException("No Service For Reference"))
                    End If
                    vector_.add(osgiServiceInterface_)
                End If
            jcontinue1:
                index += 1
            Loop
            End If
            jbreak1:
        End If
        Return vector_
        End Function
    End Class

End Namespace


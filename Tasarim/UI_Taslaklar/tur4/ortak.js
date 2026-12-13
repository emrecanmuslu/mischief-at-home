// Ortak simge seti: sayfanın başına gömülür, <use href="#i-..."> ile kullanılır (dış ağ yok).
(function(){
  var s = ''
  + '<svg width="0" height="0" style="position:absolute" aria-hidden="true"><defs>'
  + '<symbol id="i-kalp" viewBox="0 0 24 24"><path fill="currentColor" d="M12 21s-7.6-4.7-9.6-9.4C1.1 8.3 3.1 4.6 6.7 4.6c2.2 0 3.6 1.2 5.3 3.2 1.7-2 3.1-3.2 5.3-3.2 3.6 0 5.6 3.7 4.3 7C19.6 16.3 12 21 12 21z"/></symbol>'
  + '<symbol id="i-yildiz" viewBox="0 0 24 24"><path fill="currentColor" d="M12 2.6l2.9 6 6.6.9-4.8 4.6 1.2 6.6L12 17.5l-5.9 3.2 1.2-6.6-4.8-4.6 6.6-.9z"/></symbol>'
  + '<symbol id="i-cark" viewBox="0 0 24 24"><path fill="currentColor" fill-rule="evenodd" d="M19.4 13.1a7.4 7.4 0 0 0 0-2.2l2.1-1.6-2-3.5-2.5 1a7.6 7.6 0 0 0-1.9-1.1L14.8 3h-4l-.4 2.7a7.6 7.6 0 0 0-1.9 1.1L6 5.8l-2 3.5 2.1 1.6a7.4 7.4 0 0 0 0 2.2L4 14.7l2 3.5 2.5-1a7.6 7.6 0 0 0 1.9 1.1l.4 2.7h4l.4-2.7a7.6 7.6 0 0 0 1.9-1.1l2.5 1 2-3.5zM12.8 15.4a3.4 3.4 0 1 1 0-6.8 3.4 3.4 0 0 1 0 6.8z"/></symbol>'
  + '<symbol id="i-harita" viewBox="0 0 24 24"><path fill="none" stroke="currentColor" stroke-width="2.4" stroke-linejoin="round" d="M3 6.5l6-2.5 6 2.5 6-2.5v13.5l-6 2.5-6-2.5-6 2.5z M9 4v13.5 M15 6.5V20"/></symbol>'
  + '<symbol id="i-dur" viewBox="0 0 24 24"><rect x="6" y="5" width="4.2" height="14" rx="1.6" fill="currentColor"/><rect x="13.8" y="5" width="4.2" height="14" rx="1.6" fill="currentColor"/></symbol>'
  + '<symbol id="i-oynat" viewBox="0 0 24 24"><path fill="currentColor" d="M8 4.8c0-1 1.1-1.6 1.9-1.1l10.2 6.9c.8.6.8 1.7 0 2.3L9.9 19.8c-.8.5-1.9-.1-1.9-1.1z"/></symbol>'
  + '<symbol id="i-tekrar" viewBox="0 0 24 24"><path fill="none" stroke="currentColor" stroke-width="2.8" stroke-linecap="round" d="M19 12a7 7 0 1 1-2.1-5"/><path fill="currentColor" d="M20.5 3.2v6.3h-6.3z"/></symbol>'
  + '<symbol id="i-ev" viewBox="0 0 24 24"><path fill="currentColor" d="M12 3.2 2.6 11c-.6.5-.2 1.4.5 1.4H5V20c0 .6.4 1 1 1h4v-5h4v5h4c.6 0 1-.4 1-1v-7.6h1.9c.7 0 1.1-.9.5-1.4z"/></symbol>'
  + '<symbol id="i-ses" viewBox="0 0 24 24"><path fill="currentColor" d="M4 9h3.5L12 5v14l-4.5-4H4z"/><path fill="none" stroke="currentColor" stroke-width="2.2" stroke-linecap="round" d="M15.5 9a4.2 4.2 0 0 1 0 6M18.2 6.5a8 8 0 0 1 0 11"/></symbol>'
  + '<symbol id="i-muzik" viewBox="0 0 24 24"><path fill="currentColor" d="M9 6.5 19 4v11.3a2.9 2.9 0 1 1-2-2.7V7.6l-6 1.5v8.2a2.9 2.9 0 1 1-2-2.7z"/></symbol>'
  + '<symbol id="i-kilit" viewBox="0 0 24 24"><path fill="none" stroke="currentColor" stroke-width="2.6" d="M7.5 11V8a4.5 4.5 0 0 1 9 0v3"/><rect x="5" y="10.5" width="14" height="10.5" rx="2.6" fill="currentColor"/></symbol>'
  + '<symbol id="i-el" viewBox="0 0 24 24"><path fill="currentColor" d="M5.2 12.6c-.8-.9.3-2.4 1.5-1.7l1.6 1.1V5.6c0-1.6 2.3-1.6 2.3 0V11h.6V3.9c0-1.6 2.3-1.6 2.3 0V11h.6V4.8c0-1.6 2.3-1.6 2.3 0V11h.6V7.2c0-1.6 2.2-1.6 2.2 0v7.4c0 4-2.9 7.1-6.8 7.1-2.4 0-4.2-1.1-5.5-2.9z"/></symbol>'
  + '<symbol id="i-kucak" viewBox="0 0 24 24"><circle cx="12" cy="6.2" r="3.2" fill="currentColor"/><path fill="currentColor" d="M12 10.5c-2.2 0-3.7 1.1-4.4 2.4L4.6 10c-.9-.8-2.2.4-1.4 1.4l3.9 4.6V21h9.8v-5l3.9-4.6c.8-1-.5-2.2-1.4-1.4l-3 2.9c-.7-1.3-2.2-2.4-4.4-2.4z"/></symbol>'
  + '<symbol id="i-vazo" viewBox="0 0 24 24"><path fill="currentColor" d="M9 3h6v2.2c0 .8 2.8 2.6 2.8 7.3 0 4.6-2.3 8.5-5.8 8.5s-5.8-3.9-5.8-8.5C6.2 7.8 9 6 9 5.2z"/></symbol>'
  + '<symbol id="i-ampul" viewBox="0 0 24 24"><path fill="currentColor" d="M12 2.5a6.8 6.8 0 0 0-4 12.3c.7.5 1 1.2 1 2v.7h6v-.7c0-.8.4-1.5 1-2a6.8 6.8 0 0 0-4-12.3z"/><rect x="9" y="18.6" width="6" height="2" rx="1" fill="currentColor"/><rect x="10" y="21.2" width="4" height="1.6" rx=".8" fill="currentColor"/></symbol>'
  + '<symbol id="i-ayicik" viewBox="0 0 64 64">'
  +   '<circle cx="17" cy="16" r="8" fill="#9a6b4c"/><circle cx="47" cy="16" r="8" fill="#9a6b4c"/><circle cx="17" cy="16" r="4" fill="#e2b28a"/><circle cx="47" cy="16" r="4" fill="#e2b28a"/>'
  +   '<ellipse cx="32" cy="46" rx="17" ry="15" fill="#9a6b4c"/><ellipse cx="32" cy="48" rx="9" ry="8" fill="#e2b28a"/>'
  +   '<circle cx="32" cy="27" r="16" fill="#a87756"/><ellipse cx="32" cy="32" rx="7" ry="5.5" fill="#e2b28a"/>'
  +   '<circle cx="26" cy="25" r="2.3" fill="#3b2a20"/><circle cx="38" cy="25" r="2.3" fill="#3b2a20"/><ellipse cx="32" cy="30.5" rx="2.6" ry="2" fill="#3b2a20"/>'
  +   '<path d="M20 42 l6 -3 M44 42 l-6 -3" stroke="#7d5238" stroke-width="5" stroke-linecap="round"/>'
  +   '<path d="M23 37 l18 0" stroke="#c8604a" stroke-width="3.5" stroke-linecap="round"/>'
  +   '<circle cx="32" cy="27" r="15.5" fill="none" stroke="#fff" stroke-opacity=".6" stroke-width="1.2" stroke-dasharray="2.5 2.5"/>'
  + '</symbol>'
  + '</defs></svg>';
  document.body.insertAdjacentHTML('afterbegin', s);
})();

// Yardımcı: "n" adet yıldız (dolu sayısı d) üreten küçük işaretleme
function yildizlar(d, boy, renk){
  var h = '';
  for (var i = 0; i < 3; i++)
    h += '<svg class="ic" style="width:'+boy+'px;height:'+boy+'px;color:'+(i < d ? (renk||'#e2a441') : 'rgba(90,60,40,.25)')+'"><use href="#i-yildiz"/></svg>';
  return h;
}

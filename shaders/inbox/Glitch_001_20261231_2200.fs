/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dynamic RGB chromatic split waves and fast-scrolling neon data streams fracture the display horizontally.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uGlitchFreq", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 40.0 }, { "NAME": "uSplitAmount", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float slice = step(0.95, sin(uv.y * uGlitchFreq + t * 10.0));
    float offset = slice * uSplitAmount * (1.0 + audioKick * 2.0);
    
    float rChan = sin((uv.x + offset) * 10.0 + t * 5.0);
    float gChan = sin(uv.x * 10.0 + t * 5.0);
    float bChan = sin((uv.x - offset) * 10.0 + t * 5.0);
    
    vec3 col = vec3(rChan, gChan, bChan);
    col = smoothstep(0.5, 0.95, col) * vec3(0.2, 0.9, 1.0);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}

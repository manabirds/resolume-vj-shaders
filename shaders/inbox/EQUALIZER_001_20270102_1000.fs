/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp vertical columns of segmented LED spectrum pills mirror symmetrically across pure black darkness, pulsing upward with snapping envelope energy beneath slowly descending luminous peak-hold caps.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float x = abs(uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    float bars = uBarCount;
    float colIndex = floor(x * bars);
    float localX = fract(x * bars) - 0.5;
    
    float audioEnv = (colIndex < bars * 0.33) ? pow(clamp(uAudioLow, 0.0, 1.0), 2.5)
                   : (colIndex < bars * 0.66) ? pow(clamp(uAudioMid, 0.0, 1.0), 2.5)
                   : pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
                   
    float height = 0.2 + 0.5 * sin(colIndex * 0.5 + t) + audioEnv * 0.6;
    float segY = floor(uv.y * uSegments) / uSegments;
    
    float active = step(segY, height) * step(0.0, segY) * step(abs(localX), 0.35);
    float peak = step(abs(uv.y - height), 0.02) * step(abs(localX), 0.4);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * active;
    col += vec3(1.0, 0.1, 0.8) * peak;
    col *= smoothstep(1.15, 0.75, x);
    
    float lum = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(lum, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

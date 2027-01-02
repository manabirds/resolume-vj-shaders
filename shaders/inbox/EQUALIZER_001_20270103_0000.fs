/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric LED audio spectrum bars scale vertically with crisp peak-hold decay segments, leaving the central frame open for clear composition.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float x = abs(uv.x);
    float barId = floor(x * uBarCount);
    float barUV = fract(x * uBarCount);
    
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float height = 0.3 + 0.4 * sin(barId * 0.5 + t) + bass * 0.4;
    if (barId > uBarCount * 0.6) height += high * 0.3;
    else height += mid * 0.3;
    
    float segY = floor(uv.y * uSegments + uSegments * 0.5) / uSegments;
    float segMask = step(segY, height) * step(0.1, barUV) * step(barUV, 0.9);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * segMask + vec3(1.0, 0.2, 0.8) * step(abs(segY - height), 0.05);
    col = col / (1.0 + col);
    
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, lum) * smoothstep(0.9, 0.5, x);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

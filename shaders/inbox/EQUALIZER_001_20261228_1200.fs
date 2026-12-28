/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetric vertical LED spectrum bars feature weighted peak-hold caps floating above a wide pitch-black center.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float x = abs(uv.x);
    
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float mid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float barId = floor(x * uBarCount);
    float barHeight = 0.2 + 0.5 * sin(barId * 0.5 + TIME * uSpeed) + bass * 0.6;
    if (barId > uBarCount * 0.6) barHeight += high * 0.4;
    else barHeight += mid * 0.3;
    
    vec2 gv = vec2(fract(x * uBarCount) - 0.5, fract(uv.y * uSegments) - 0.5);
    float cell = smoothstep(0.4, 0.35, abs(gv.x)) * smoothstep(0.4, 0.35, abs(gv.y));
    
    float segY = floor((uv.y + 0.5) * uSegments) / uSegments;
    float active = step(segY, barHeight) * step(0.0, uv.y + 0.5);
    
    vec3 col = vec3(0.0, 0.6, 1.0) * cell * active;
    if (segY > barHeight - 0.08 && segY <= barHeight) {
        col = vec3(1.0, 0.0, 0.8) * cell;
    }
    
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}

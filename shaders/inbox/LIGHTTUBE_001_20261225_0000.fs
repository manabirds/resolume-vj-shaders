/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical wall of vertical architectural LED light tubes with center logo gap.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.06 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 }, { "NAME": "uSegLen", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    
    float xId = floor((uv.x + 1.0) * uTubeCount * 0.5);
    float tubeX = (xId / uTubeCount) * 2.0 - 1.0;
    
    float dX = abs(uv.x - tubeX);
    float safeMask = step(uCenterGap, abs(uv.y));
    
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float dir = (mod(xId, 2.0) == 0.0) ? uDirection : -uDirection;
    float yPhase = uv.y * uSegLen + t * dir * 2.0;
    
    float seg = smoothstep(0.3, 0.0, abs(fract(yPhase) - 0.5)) * (1.0 + audio * 3.0);
    
    float tube = smoothstep(0.015, 0.0, dX) * seg * safeMask;
    float intensity = tube * (uGlow * 50.0);
    
    vec3 col = vec3(0.8, 0.95, 1.0) * intensity + vec3(0.0, 0.6, 1.0) * intensity * 0.5;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

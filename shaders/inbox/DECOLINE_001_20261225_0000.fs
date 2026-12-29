/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Art Deco architectural line art framing a center logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.05 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    
    vec2 st = vec2(abs(uv.x), uv.y);
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float archDist = 1e5;
    for (int i = 0; i < 12; i++) {
        if (float(i) >= uStepCount) continue;
        float r = 0.2 + float(i) * 0.05;
        float d = abs(length(uv - vec2(0.0, -0.3)) - r);
        archDist = min(archDist, d);
    }
    
    float safeMask = step(uCenterGap, length(uv));
    float archLine = smoothstep(0.005, 0.0, archDist) * safeMask;
    
    float pillarD = abs(st.x - 0.35) * step(-0.4, uv.y) * step(uv.y, 0.4);
    float pillarLine = smoothstep(0.005, 0.0, pillarD);
    
    float sweep = smoothstep(0.1, 0.0, abs(uv.y - sin(t) * 0.3)) * pillarLine * (1.0 + audio * 3.0);
    
    float intensity = (archLine + pillarLine + sweep) * (uGlow * 40.0);
    vec3 col = vec3(0.9, 0.95, 1.0) * intensity + vec3(1.0, 0.85, 0.4) * archLine * 0.5;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

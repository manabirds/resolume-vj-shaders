/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Sleek futuristic Art Deco stepped arches, fluted double pilasters, and sunburst corner lines frame a broad pitch-black central marquee zone with sequential upward illumination. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.8, "MIN": 1.0, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float ax = abs(uv.x);
    float ay = uv.y;
    
    float centerMask = smoothstep(uCenterGap - 0.05, uCenterGap + 0.05, ax);
    
    float arch = 0.0;
    int steps = int(uStepCount);
    for (int i = 0; i < 12; i++) {
        if (float(i) >= float(steps)) break;
        float offset = float(i) * 0.04;
        vec2 boxUv = uv;
        boxUv.y -= 0.2 + float(i) * 0.03;
        float b = max(abs(boxUv.x) - (0.5 + offset), abs(boxUv.y) - (0.15 + float(i) * 0.02));
        float edge = smoothstep(0.008, 0.002, abs(b));
        arch += edge * (1.0 - float(i) * 0.1);
    }
    
    float rayAng = atan(uv.y - 0.8, ax);
    float rays = sin(rayAng * uRayCount + TIME * uSpeed * 1.5) * 0.5 + 0.5;
    rays *= smoothstep(0.5, 0.9, length(uv - vec2(0.0, 0.8)));
    
    float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float sweep = sin(ay * 4.0 - TIME * uSpeed * 3.0 + phase * 6.2831853) * 0.5 + 0.5;
    sweep = pow(sweep, 2.0) * (1.0 + 1.5 * bassBoost);
    
    vec3 col = vec3(0.8, 0.88, 0.95) * arch * uGlow;
    col += vec3(0.95, 0.85, 0.6) * rays * 0.8;
    col += vec3(0.1, 0.7, 0.9) * sweep * (1.0 - centerMask) * 0.6;
    
    col *= (1.0 - centerMask * 0.85);
    
    float l = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, l);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}

/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic Art Deco architectural line art framing a center logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.002, "MAX": 0.03 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uStepCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uRayCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec2 cuv = abs(uv);
    float steps = 0.0;
    for(int i = 0; i < 12; i++) {
        if (float(i) >= uStepCount) break;
        float boxSize = 0.4 + float(i) * 0.08;
        vec2 dbox = abs(cuv - boxSize);
        float line = min(dbox.x, dbox.y);
        steps += smoothstep(0.01, 0.0, line);
    }
    
    float sweep = sin(r * 10.0 - loopProgress * 6.2831853) * 0.5 + 0.5;
    sweep *= (1.0 + audioMod * 2.0);
    
    vec3 col = vec3(0.8, 0.9, 1.0) * steps * uGlow * 50.0 + vec3(0.2, 0.6, 0.9) * sweep * 0.5;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

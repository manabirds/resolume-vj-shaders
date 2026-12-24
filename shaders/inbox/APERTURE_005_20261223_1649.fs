/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision geometric optical iris shutter on pure black background with logo safe center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.35, "MAX": 1.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 32.0, "MIN": 8.0, "MAX": 64.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float openAmt = max(uOpenAmount + kick * 0.15, 0.35);
    
    float segment = 6.2831853 / uBlades;
    float aMod = mod(theta + t * 0.2, segment) - segment * 0.5;
    
    float bladeEdge = abs(aMod) - openAmt * (0.5 + 0.3 * sin(r * 4.0 - t));
    float bladeMask = smoothstep(0.01, 0.002, abs(bladeEdge));
    
    float ticks = abs(sin(theta * uTickDensity)) * step(0.4, r) * step(r, 0.48);
    
    vec3 col = vec3(0.0);
    vec3 iceBlue = vec3(0.0, 0.8, 1.0);
    vec3 deepSapphire = vec3(0.05, 0.1, 0.4);
    
    col += iceBlue * bladeMask * uGlow;
    col += deepSapphire * smoothstep(0.5, 0.3, r) * 0.5;
    col += vec3(0.8, 0.9, 1.0) * ticks * uGlow;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}

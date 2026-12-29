/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Futuristic concentric HUD chronograph rings feature precise tick marks and chasing arc segments that frame a clean, protected pitch-black center.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.8 }, { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 }, { "NAME": "uDirection", "TYPE": "bool", "DEFAULT": true }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float loopProgress = mod(TIME * uSpeed * 0.1, 1.0);
    float t = loopProgress * 6.2831853;
    float theta = atan(uv.y, uv.x);
    float audioBump = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float dirFactor = uDirection ? 1.0 : -1.0;
    float ringPattern = abs(fract(r * uRingCount - t * dirFactor) - 0.5);
    float ringMask = smoothstep(0.05, 0.0, ringPattern);
    
    float tick = abs(sin(theta * uTickDensity));
    float tickMask = step(0.8, tick) * ringMask;
    
    vec3 cyan = vec3(0.1, 0.9, 1.0);
    vec3 silver = vec3(0.9, 0.95, 1.0);
    vec3 sapphire = vec3(0.05, 0.2, 0.8);
    
    vec3 col = mix(sapphire, cyan, ringMask) * uGlow;
    col += silver * tickMask * (1.0 + audioBump);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Concentric glowing HUD chronograph dial rings with center logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uRingCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 36.0, "MIN": 12.0, "MAX": 72.0 }, { "NAME": "uDirection", "TYPE": "float", "DEFAULT": 1.0, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * uDirection, 8.0) * 0.78539816;
    float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) + pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    float r = length(uv) * uScale;
    float theta = atan(uv.y, uv.x);
    
    float mask = step(uCenterGap, r);
    
    float ringVal = 0.0;
    int count = int(uRingCount + 0.5);
    for (int i = 1; i <= 8; i++) {
        if (float(i) > float(count)) continue;
        float targetR = float(i) * 0.15 + uCenterGap;
        float ringDist = abs(r - targetR);
        float arc = step(0.5, sin(theta * 2.0 + t * float(i)));
        float ring = (1.0 - smoothstep(0.0, 0.015, ringDist)) * arc;
        ringVal += ring;
    }
    
    float ticks = step(0.85, fract(theta * uTickDensity / 6.2831853 + t));
    float tickRing = (1.0 - smoothstep(0.0, 0.008, abs(r - (uCenterGap - 0.02)))) * ticks;
    
    float total = (ringVal + tickRing) * mask * uGlow * (1.0 + audioP * 0.5);
    
    vec3 col = vec3(0.6, 0.9, 1.0) * total + vec3(0.1, 0.4, 0.9) * ringVal * 0.5;
    col = (1.0 - exp(-col * 1.3));
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-axis interlocking gimbal rings rotate smoothly, etched with precise anti-aliased degree ticks and starlight pips.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.44, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uAudioReact", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uExposure", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.6, "MAX": 1.4 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 } ] }*/
float shapedFft(float rawFft, float timeVal, float freqHz) {
    float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
    return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = shapedFft(audioBass, TIME, 1.2) * uAudioReact;
    
    float r = length(uv);
    float safeMask = smoothstep(uCenterGap - 0.04, uCenterGap + 0.04, r);
    
    float ang = atan(uv.y, uv.x);
    float ring1 = abs(r - (0.55 + bass * 0.05));
    float ring2 = abs(r - 0.72);
    
    float ticks1 = step(0.85, abs(sin(ang * 36.0 + t)));
    float ticks2 = step(0.9, abs(cos(ang * 24.0 - t)));
    
    float line1 = (0.01 / (ring1 + 0.003)) * (0.5 + 0.5 * ticks1);
    float line2 = (0.01 / (ring2 + 0.003)) * (0.5 + 0.5 * ticks2);
    
    vec3 col = vec3(1.0, 0.85, 0.4) * line1 + vec3(0.4, 0.8, 1.0) * line2;
    col *= uGlow * uExposure * safeMask;
    col = col / (1.0 + col);
    
    float alpha = smoothstep(0.02, 0.08, max(col.r, max(col.g, col.b))) * safeMask;
    gl_FragColor = vec4(col * alpha, alpha);
}

/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Precision geometric optical iris shutter with LED overlay and center logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.3, "MAX": 3.0 }, { "NAME": "uBlades", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uOpenAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.35, "MAX": 1.0 }, { "NAME": "uTickDensity", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    
    float r = length(uv) * uScale;
    float a = atan(uv.y, uv.x);
    
    float blades = max(4.0, floor(uBlades));
    float angleStep = 6.2831853 / blades;
    float sector = mod(a, angleStep) - angleStep * 0.5;
    
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float openAmt = max(0.35, uOpenAmount + 0.15 * sin(t) + kick * 0.2);
    
    float bladeEdge = abs(sector) - (0.4 * openAmt);
    float bladeLine = smoothstep(0.02, 0.0, abs(bladeEdge));
    
    float ring = abs(r - openAmt * 1.5);
    float ringLine = smoothstep(0.03, 0.0, ring);
    
    float ticks = abs(sin(a * uTickDensity));
    float tickRing = smoothstep(0.05, 0.0, abs(r - 1.8) * (1.0 - ticks));
    
    vec3 col = vec3(0.0);
    vec3 iceBlue = vec3(0.0, 0.8, 1.0);
    vec3 whiteCore = vec3(0.9, 0.95, 1.0);
    vec3 deepSapphire = vec3(0.1, 0.2, 0.6);
    
    col += iceBlue * bladeLine * uGlow;
    col += whiteCore * ringLine * (1.2 + kick);
    col += deepSapphire * tickRing * 0.8;
    
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

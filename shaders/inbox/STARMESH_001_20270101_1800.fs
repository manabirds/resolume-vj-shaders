/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Intricate sacred geometry star polygon wireframes weave an ornate glowing halo around a dark logo safe zone.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 8.0, "MIN": 6.0, "MAX": 16.0 }, { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed * 0.2, 8.0);
    float kick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float high = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    // Safe zone mask
    float centerMask = smoothstep(uCenterGap, uCenterGap + 0.05, r);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0, 0.0, 0.0, 1.0);
        return;
    }
    
    // Angular folding for star polygon
    float vCount = floor(uVertices);
    float sector = 6.2831853 / vCount;
    float a = mod(theta + t * 0.1, sector) - sector * 0.5;
    
    // Chord lattice evaluation
    float d = abs(sin(a * uChordStep + t)) * r - (0.2 + 0.05 * kick);
    float line = 0.008 / (abs(d) + 0.002);
    
    // Concentric harmonic rings
    float ring = sin(r * 25.0 - t * 2.0 + high * 3.0);
    float ringLine = smoothstep(0.9, 1.0, abs(ring)) * 0.5;
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.8, 1.0) * line * uGlow;
    col += vec3(0.9, 0.9, 1.0) * ringLine * (1.0 - r);
    col += vec3(0.5, 0.2, 0.9) * (1.0 - smoothstep(0.3, 0.9, r)) * 0.3;
    
    col *= centerMask;
    col = col / (1.0 + col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}

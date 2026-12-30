/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An intricate symmetrical sacred-geometry star polygon lattice frames a pitch-black circular center logo safe zone with glowing neon tracer lines.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.35, "MAX": 0.7 }, { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 8.0, "MIN": 6.0, "MAX": 16.0 }, { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed * 0.2, 6.2831853);

    float audioBass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioTreble = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

    float verts = floor(uVertices + 0.5);
    float sector = 6.2831853 / verts;
    float fa = mod(a + t, sector) - sector * 0.5;
    
    vec2 p = vec2(cos(fa), sin(fa)) * r * uScale;
    float d = abs(p.y - p.x * tan(3.14159265 * uChordStep / verts));
    float lineW = 0.03 / max(uScale, 1.0);
    float luma = smoothstep(lineW + 0.02, lineW, d) * smoothstep(uCenterGap, uCenterGap + 0.05, r);

    luma *= (1.0 + audioBass * 1.5);
    vec3 col = luma * mix(vec3(0.1, 0.8, 1.0), vec3(0.8, 0.2, 1.0), sin(r * 4.0 - t) * 0.5 + 0.5);
    col *= uGlow + audioTreble;
    col = col / (1.0 + col);
    luma = smoothstep(0.02, 0.08, dot(col, vec3(0.2126, 0.7152, 0.0722)));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

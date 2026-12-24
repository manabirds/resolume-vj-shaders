/*{ "ISFVSN": "2.0", "CATEGORIES": ["HEXGRID"], "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing hexagonal grid with propagating energy waves.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 }, { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 }, { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hexDist(vec2 p) {
    p = abs(p);
    return max(dot(p, normalize(vec2(1.0, 1.73205))), p.x);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopP = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopP * 6.2831853;
    
    vec2 p = uv * uScale;
    float am = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    float hDist = hexDist(fract(p) - 0.5);
    float edge = 1.0 - smoothstep(uEdgeWidth, uEdgeWidth + 0.02, hDist);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * edge;
    col += vec3(0.9, 0.1, 0.8) * sin(t + length(uv) * 4.0) * am * edge;
    
    float luma = max(col.r, max(col.g, col.b));
    luma = smoothstep(0.02, 0.08, luma);
    col *= luma;
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

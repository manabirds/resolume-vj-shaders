/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing hexagonal cells ignite selectively across a sparse honeycomb lattice over pitch-black darkness as traveling energy wavefronts cascade from tile to tile.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 }, { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 }, { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 p = uv * uScale;
    
    vec2 q = vec2(p.x * 1.1547, p.y + p.x * 0.5773);
    vec2 pi = floor(q);
    vec2 pf = fract(q);
    
    float hexDist = max(abs(pf.x), abs(pf.y));
    float edge = smoothstep(uEdgeWidth, uEdgeWidth - 0.02, abs(hexDist - 0.5));
    
    float midVal = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float wave = sin(length(pi) * 0.5 - t * 3.0 + uWaveMode * 6.2831853);
    
    vec3 hexCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.2, 0.9), wave * 0.5 + 0.5);
    vec3 col = hexCol * edge * (1.0 + midVal * 1.5);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

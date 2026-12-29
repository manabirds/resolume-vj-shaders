/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Expanding soliton energy wavefronts ignite crisp hexagonal cell borders across a wide tilted honeycomb lattice while dormant regions fade seamlessly into pitch black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 18.0 }, { "NAME": "uEdgeWidth", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.01, "MAX": 0.12 }, { "NAME": "uWaveMode", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hexDist(vec2 p) {
    p = abs(p);
    return max(dot(p, normalize(vec2(1.0, 1.73205))), p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec2 r = vec2(1.0, 1.73205);
    vec2 h = r * 0.5;
    vec2 a = mod(uv, r) - h;
    vec2 b = mod(uv - h, r) - h;
    vec2 gv = dot(a, a) < dot(b, b) ? a : b;
    
    float dist = hexDist(gv);
    float dEdge = abs(dist - 0.45);
    
    float wave = sin(length(uv) * 2.0 - t * 3.0 + uWaveMode * 6.2831);
    float pulse = smoothstep(0.0, 0.2, abs(wave)) * (1.0 + audioMod * 2.0);
    
    float line = (uEdgeWidth / max(dEdge, 0.001)) * pulse;
    vec3 col = vec3(0.1, 0.7, 0.9) * line;
    col += vec3(0.8, 0.2, 0.9) * line * 0.5;
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}

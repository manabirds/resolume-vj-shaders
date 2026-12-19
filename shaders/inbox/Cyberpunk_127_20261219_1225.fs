/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGateCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "uBloom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float kick = pow(clamp(uAudioBass + audioBass, 0.0, 1.0), 2.5);

    vec3 col = vec3(0.0);
    float forward = mod(TIME * uSpeed * 2.0, 1.0);

    for (int i = 0; i < 8; i++) {
        float fi = float(i);
        float z = fi - forward;
        if (z < 0.1) continue;
        
        float scale = 1.0 / (z * 0.6);
        vec2 p = uv * scale;
        
        float rot = z * 0.15 + sin(t) * 0.2;
        float c = cos(rot), s = sin(rot);
        p = mat2(c, -s, s, c) * p;

        float dHex = abs(sdHexagon(p, 0.8 + kick * 0.2)) / scale;
        float glow = (0.0035 * uBloom) / (dHex + 0.002);
        
        vec3 neonCol = mix(vec3(0.0, 1.0, 0.9), vec3(1.0, 0.0, 0.6), fract(fi * 0.25 + hueShift));
        col += neonCol * glow * exp(-z * 0.35);
    }

    col += vec3(0.9, 0.1, 0.5) * kick * 0.3;
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

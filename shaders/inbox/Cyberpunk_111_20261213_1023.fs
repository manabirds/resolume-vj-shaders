/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateRepeat", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "laserBloom", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 1.5 },
    { "NAME": "tunnelFov", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.6, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "neonCyan", "TYPE": "color", "DEFAULT": [0.0, 0.95, 1.0, 1.0] },
    { "NAME": "neonMagenta", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.65, 1.0] }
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
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.6 + audioBass * 0.9);

    vec3 col = vec3(0.0);
    const int numGates = 14;

    for (int i = 0; i < numGates; i++) {
        float fi = float(i);
        float z = mod(fi * 0.6 - loopProgress * 8.4 * gateRepeat, 8.4);
        if (z < 0.2) continue;

        float pScale = tunnelFov / z;
        vec2 p = uv * pScale;

        float rotAngle = sin(z * 0.4 + t) * 0.3;
        mat2 rotM = mat2(cos(rotAngle), -sin(rotAngle), sin(rotAngle), cos(rotAngle));
        p = rotM * p;

        float dHex = abs(sdHexagon(p, 1.25)) - 0.025;
        float beam = smoothstep(0.08 * pScale, 0.005, dHex);
        float depthFade = smoothstep(8.4, 1.2, z);

        vec3 gateCol = mix(neonCyan.rgb, neonMagenta.rgb, 0.5 + 0.5 * sin(fi * 0.8 + t));
        col += beam * gateCol * depthFade * (1.2 + beat * 0.4);

        // Cross Laser Beams
        float crossX = smoothstep(0.03 * pScale, 0.0, abs(abs(p.x) - abs(p.y))) * step(length(p), 1.3);
        col += crossX * neonMagenta.rgb * depthFade * 0.7;
    }

    // V-Fan Concert Lasers
    float fanLaser1 = smoothstep(0.008, 0.001, abs(uv.y - abs(uv.x) * 0.7 + 0.2 * sin(t * 2.0)));
    float fanLaser2 = smoothstep(0.008, 0.001, abs(uv.y - abs(uv.x) * 0.35 - 0.1 * cos(t * 2.0)));
    col += fanLaser1 * neonCyan.rgb * 1.6 * (1.0 + beat);
    col += fanLaser2 * neonMagenta.rgb * 1.4 * (1.0 + beat);

    if (hueShift > 0.01) {
        vec3 tint = 0.5 + 0.5 * cos(hueShift * 6.2831853 + vec3(0.0, 2.0, 4.0));
        col *= tint * 1.4;
    }

    col *= laserBloom;
    col = clamp(col / (1.0 + col * 0.2), 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

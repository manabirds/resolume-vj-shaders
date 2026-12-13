/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateSlices", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "beamGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "edgeSharpness", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.15, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * speed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 6.0) * (0.5 + audioBass);

    vec2 st = uv;
    st.x = abs(st.x); // Mirror industrial symmetry

    float gateY = fract(st.y * gateSlices * 0.5 + sin(t) * 0.25);
    float gateSlide = smoothstep(0.1, 0.9, 0.5 + 0.5 * sin(t + floor(st.y * gateSlices * 0.5) * 1.5));
    float blockX = 0.25 + gateSlide * 0.2;

    float dMonolith = max(st.x - blockX, abs(gateY - 0.5) - 0.42);
    float dTruss = abs(st.x - st.y * 0.6) - 0.015;
    float dColumn = abs(st.x - 0.72) - 0.03;
    float dCenterCut = st.x - 0.08;

    vec2 eps = vec2(0.005, 0.0);
    float h = smoothstep(0.02, -0.02, dMonolith);
    float hx = smoothstep(0.02, -0.02, max((st.x + eps.x) - blockX, abs(gateY - 0.5) - 0.42));
    float hy = smoothstep(0.02, -0.02, max(st.x - blockX, abs(fract((st.y + eps.x) * gateSlices * 0.5 + sin(t) * 0.25) - 0.5) - 0.42));
    vec3 normal = normalize(vec3(hx - h, hy - h, 0.15));

    vec3 lightPos = vec3(cos(t) * 0.6, sin(t) * 0.6, 0.8);
    float diff = max(dot(normal, normalize(lightPos)), 0.0);
    float spec = pow(max(dot(reflect(-vec3(0.0, 0.0, 1.0), normal), normalize(lightPos)), 0.0), edgeSharpness);

    vec3 gunmetal = vec3(0.12, 0.13, 0.15) + diff * 0.45 + spec * 1.2;
    float monoEdge = smoothstep(0.015, 0.0, abs(dMonolith));
    float trussLine = smoothstep(0.01, 0.0, dTruss) * step(0.1, st.x) * step(st.x, 0.7);
    float columnEdge = smoothstep(0.01, 0.0, dColumn);

    vec3 laserAccent = mix(accentColor.rgb, vec3(0.0, 1.0, 0.9), hueShift);
    float laserPulse = smoothstep(0.008, 0.001, abs(st.x - blockX)) * (1.2 + beat * 1.5);

    vec3 col = vec3(0.0);
    if (dMonolith < 0.0 && dCenterCut > 0.0) {
        col = gunmetal;
    }
    col += monoEdge * laserAccent * 1.5;
    col += trussLine * vec3(0.7, 0.75, 0.85) * 0.9;
    col += columnEdge * vec3(0.8, 0.85, 0.9) * 0.8;
    col += laserPulse * laserAccent * 2.0;

    float floorGlow = smoothstep(0.7, 0.0, abs(uv.y + 0.6)) * laserPulse * 0.5;
    col += floorGlow * laserAccent;

    col *= beamGlow;
    col = clamp(col / (1.0 + col * 0.25), 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

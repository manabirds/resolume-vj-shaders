/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateOpening", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0;
    float ang = loopT * 6.2831853;
    
    vec2 st = uv;
    st.x = abs(st.x);
    
    float slide = sin(ang + floor(st.y * 4.0)) * 0.3 * gateOpening;
    float panel = step(0.4 + slide, st.x);
    float edge = smoothstep(0.01, 0.0, abs(st.x - (0.4 + slide)));
    
    vec3 metal = vec3(0.15, 0.16, 0.18) * (0.8 + 0.4 * sin(st.y * 100.0));
    vec3 laser = mix(vec3(1.0, 0.0, 0.2), vec3(0.0, 0.8, 1.0), hueShift);
    
    float pulse = 1.0 + audioBass * 1.5;
    vec3 col = mix(vec3(0.0), metal, panel);
    col += laser * edge * 2.5 * pulse;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}

/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateWidth", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.25, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    
    vec2 p = uv;
    float slide = sin(t) * 0.12 + beat * 0.04;
    float gateOffset = gateWidth + slide;
    
    // Interlocking brutalist sliding monoliths
    vec2 pL = p - vec2(-gateOffset, 0.0);
    vec2 pR = p - vec2(gateOffset, 0.0);
    float dL = boxSDF(pL, vec2(0.35, 0.85));
    float dR = boxSDF(pR, vec2(0.35, 0.85));
    
    // Heavy teeth
    float toothL = boxSDF(pL - vec2(0.35, sign(sin(p.y * 12.0)) * 0.06), vec2(0.08, 0.08));
    float toothR = boxSDF(pR + vec2(0.35, sign(cos(p.y * 12.0)) * 0.06), vec2(0.08, 0.08));
    dL = min(dL, toothL);
    dR = min(dR, toothR);
    float gateSDF = min(dL, dR);
    
    // Normal & Specular Lighting
    vec2 eps = vec2(0.003, 0.0);
    vec2 n = normalize(vec2(
        boxSDF(uv + eps.xy, vec2(0.35, 0.85)) - boxSDF(uv - eps.xy, vec2(0.35, 0.85)),
        boxSDF(uv + eps.yx, vec2(0.35, 0.85)) - boxSDF(uv - eps.yx, vec2(0.35, 0.85))
    ));
    vec3 lightPos = vec3(cos(t) * 0.8, sin(t * 2.0) * 0.5, 0.5);
    vec3 lDir = normalize(lightPos - vec3(uv, 0.0));
    float diff = max(dot(vec3(n, 0.4), lDir), 0.0);
    float spec = pow(max(dot(reflect(-lDir, vec3(n, 0.4)), vec3(0.0, 0.0, 1.0)), 0.0), 16.0) * metallic;
    
    vec3 metalCol = vec3(0.12, 0.14, 0.16) + diff * 0.4 + spec * 0.8;
    vec3 col = mix(vec3(0.0), metalCol, smoothstep(0.005, -0.005, gateSDF));
    
    // Laser beams along seam and boundaries
    float laserDist = abs(p.x) - 0.002;
    float laser = exp(-laserDist * (35.0 - beat * 12.0)) * laserGlow;
    float rim = exp(-abs(gateSDF) * 40.0) * 0.8;
    
    vec3 beamR = laserColor.rgb * (laser + beat * 0.5);
    vec3 rimC = accentColor.rgb * rim;
    col += beamR + rimC;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "Brutalist Metal Industrial Gate",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateColumns", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 64.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.15, 0.05, 1.0] },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float boxSDF(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0) * (0.3 + 0.7 * audioBass) * pulse;

    vec3 lightPos = vec3(cos(t) * 0.8, sin(t) * 0.6, 0.5);
    vec3 col = vec3(0.0);

    float colWidth = 1.6 / gateColumns;
    float colIdx = floor((uv.x + 0.8) / colWidth);
    float colLocalX = mod(uv.x + 0.8, colWidth) - colWidth * 0.5;

    float slideDir = mod(colIdx, 2.0) == 0.0 ? 1.0 : -1.0;
    float slide = sin(t + colIdx * 1.2) * (0.15 + beat * 0.2) * slideDir;
    vec2 gateP = vec2(colLocalX, uv.y + slide);

    float dBox = boxSDF(gateP, vec2(colWidth * 0.42, 0.65));
    float inGate = step(dBox, 0.0);

    if (inGate > 0.5) {
        vec2 eps = vec2(0.005, 0.0);
        float nx = (boxSDF(gateP + eps.xy, vec2(colWidth * 0.42, 0.65)) - boxSDF(gateP - eps.xy, vec2(colWidth * 0.42, 0.65))) / (2.0 * eps.x);
        float ny = (boxSDF(gateP + eps.yx, vec2(colWidth * 0.42, 0.65)) - boxSDF(gateP - eps.yx, vec2(colWidth * 0.42, 0.65))) / (2.0 * eps.x);
        vec3 normal = normalize(vec3(nx, ny, 0.35));

        vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
        float diff = max(dot(normal, lightDir), 0.0);
        float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), metallicRoughness);

        float brushed = sin(gateP.y * 180.0) * 0.08;
        vec3 gunmetal = vec3(0.18, 0.20, 0.22) + brushed;
        col = gunmetal * diff + vec3(0.9) * spec * 0.75;
    }

    float edge = abs(dBox);
    float laser = (0.004 / (edge + 0.005)) * laserGlow;
    col += accentColor.rgb * laser;

    float rad = length(uv);
    float mask = smoothstep(0.95, 0.3, rad);
    col *= mask;

    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

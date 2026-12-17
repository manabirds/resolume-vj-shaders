/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "panelSize", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 8.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.15, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.0, 0.8, 1.0, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.78539816;

    vec2 p = uv * panelSize;
    vec2 id = floor(p);
    vec2 gv = fract(p) - 0.5;

    float slide = sin(id.y * 3.1415 + t * 2.0) * 0.2;
    gv.x += slide;

    float dBox = sdBox(gv, vec2(0.42, 0.38));
    vec3 col = vec3(0.0);

    if (dBox < 0.0) {
        vec3 normal = normalize(vec3(gv * 2.0, 0.8));
        vec3 light = normalize(vec3(cos(t), sin(t), 1.0));
        float diff = max(0.0, dot(normal, light));
        float spec = pow(max(0.0, dot(reflect(-light, normal), vec3(0.0, 0.0, 1.0))), 16.0);
        float edge = smoothstep(-0.02, 0.0, dBox);
        vec3 metal = vec3(0.18, 0.20, 0.22) * diff + vec3(spec * 0.6);
        col = mix(metal, vec3(0.05), edge);
    }

    float laserY = sin(t * 3.0) * 0.45;
    float dLaser = abs(uv.y - laserY) - 0.002;
    float laserBeam = 0.003 / (abs(dLaser) + 0.004);

    float laserX = cos(t * 2.0) * 0.6;
    float dLaserV = abs(uv.x - laserX) - 0.002;
    laserBeam += 0.002 / (abs(dLaserV) + 0.005);

    laserBeam *= (1.0 + (audioBass + audioHigh) * 1.5);
    vec3 laserCol = mix(primaryColor.rgb, accentColor.rgb, hueShift);
    col += laserCol * laserBeam * laserGlow;

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

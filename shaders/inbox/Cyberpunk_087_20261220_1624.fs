/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "EDM Festival Symmetric Concert Lasers",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "laserBeams", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "spread", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.4, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.95, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float TWO_PI = 6.28318530718;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.x = abs(uv.x); // mirror symmetry
    vec2 origin = vec2(0.0, -0.45);
    vec2 d = uv - origin;
    float loopT = mod(TIME * speed, 8.0) * (TWO_PI / 8.0);
    float bassPulse = 1.0 + 2.0 * pow(clamp(audioBass, 0.0, 1.0), 2.2);

    vec3 col = vec3(0.0);
    for (int i = 0; i < 12; i++) {
        if (float(i) >= laserBeams) break;
        float fi = float(i);
        float baseAng = (fi / laserBeams) * spread + 0.25;
        float sweep = sin(loopT * 1.5 + fi * 0.8) * 0.15;
        float ang = baseAng + sweep;
        vec2 dir = vec2(sin(ang), cos(ang));
        float proj = dot(d, dir);
        if (proj > 0.0) {
            float dist = length(d - dir * proj);
            float core = 0.002 / (dist + 0.002);
            float glow = 0.012 / (dist * dist * 35.0 + 0.05) * glowIntensity;
            vec3 beamCol = mix(vec3(0.0, 0.9, 1.0), vec3(1.0, 0.05, 0.6), fi / laserBeams);
            col += (beamCol * glow + vec3(1.0) * core * 0.7) * bassPulse;
        }
    }

    col += vec3(0.0, 0.04, 0.1) * (1.0 - uv.y);
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    gl_FragColor = vec4(col, 1.0);
}

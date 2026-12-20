/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred Mandala Geometric Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "arms", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "rings", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }
  ]
}*/
const float TWO_PI = 6.28318530718;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (TWO_PI / 8.0);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float armSeg = TWO_PI / arms;
    float foldedTheta = abs(mod(theta + loopT * 0.1 + armSeg * 0.5, armSeg) - armSeg * 0.5);
    vec2 p = vec2(cos(foldedTheta), sin(foldedTheta)) * r;

    vec3 col = vec3(0.0);
    float bassPulse = 1.0 + 1.8 * pow(clamp(audioBass, 0.0, 1.0), 2.0);

    for (int i = 1; i <= 6; i++) {
        float fi = float(i);
        float ringR = fi * (0.08 / complexity) * bassPulse;
        float dRing = abs(r - ringR);
        float dStar = abs(p.y - sin(p.x * 12.0 + loopT * fi * 0.5) * 0.02);
        float glow = 0.002 / (min(dRing, dStar) + 0.003) * glowIntensity;

        vec3 ringCol = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + fi * 0.6 + hueShift * TWO_PI + loopT * 0.2);
        col += ringCol * glow;
    }

    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    gl_FragColor = vec4(col, 1.0);
}

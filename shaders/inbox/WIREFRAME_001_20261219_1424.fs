/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float terrain(vec2 p, float aud) {
    float edge = abs(p.x * 0.4);
    float valley = smoothstep(0.3, 1.5, edge);
    float h = sin(p.x * 1.5) * cos(p.y * 1.2) * 0.5;
    h += sin(p.x * 3.5 + p.y * 2.0) * 0.25;
    return abs(h) * valley * (1.0 + aud * 0.6);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float aud = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    float horizonY = 0.08;
    vec3 col = vec3(0.0);

    if (uv.y < horizonY) {
        float depth = max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x, 1.0) / depth;
        float loopY = mod(TIME * uSpeed, 8.0) * 2.0;
        p.y += loopY;

        float h = terrain(p, aud) * uMountainHeight;
        vec2 gridP = p * uGridDensity + vec2(0.0, h * 2.0);
        vec2 g = abs(fract(gridP - 0.5) - 0.5) / fwidth(gridP);
        float lineVal = 1.0 - min(min(g.x, g.y), 1.0);

        vec3 lineColor = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 1.0, 1.0), lineVal * 0.6);
        col = lineColor * lineVal * smoothstep(0.0, 0.4, depth);
    }

    float glow = exp(-abs(uv.y - horizonY) * 14.0) * uHorizonGlow * (1.0 + aud * 1.5);
    col += vec3(0.0, 0.6, 1.0) * glow * exp(-abs(uv.x) * 1.2);

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

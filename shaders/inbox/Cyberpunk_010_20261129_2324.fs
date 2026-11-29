/*{
  "DESCRIPTION": "Cyberpunk Neon Hologram HUD Scanner for Layer 3 Overlay",
  "CREDIT": "VJ Shader Expert",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 1.0, "MAX": 15.0 },
    { "NAME": "gridIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "laserBeam", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "rotSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    float t = TIME * speed;
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    if (glitchIntensity > 0.0) {
        float g = sin(uv.y * 50.0 + t * 10.0);
        if (abs(g) > 0.95) {
            uv.x += sin(t * 20.0) * 0.03 * glitchIntensity;
        }
    }

    float r = length(uv);
    float angle = atan(uv.y, uv.x) + t * rotSpeed;

    float ringPattern = abs(sin(r * ringDensity * 6.28318 - t * 2.0));
    float rings = smoothstep(0.85, 0.98, ringPattern) * smoothstep(0.8, 0.2, r);

    float segments = abs(sin(angle * 12.0));
    float radGrid = smoothstep(0.92, 0.98, segments) * smoothstep(0.7, 0.0, r);

    float scanAngle = mod(angle, 6.28318);
    float sweep = smoothstep(0.0, 0.3, scanAngle) * smoothstep(1.5, 0.3, scanAngle);
    float laser = sweep * laserBeam * smoothstep(0.75, 0.0, r);

    vec2 grid = abs(fract(uv * 12.0 - 0.5) - 0.5);
    float gridLine = (1.0 - smoothstep(0.01, 0.04, min(grid.x, grid.y))) * gridIntensity * smoothstep(0.7, 0.1, r);

    float totalVal = rings + radGrid * 0.5 + laser + gridLine;

    vec3 colorBase = palette(
        r * 2.0 + hueShift + t * 0.1,
        vec3(0.5, 0.5, 0.5),
        vec3(0.5, 0.5, 0.5),
        vec3(1.0, 1.0, 1.0),
        vec3(0.0, 0.33, 0.67)
    );

    vec3 finalColor = colorBase * totalVal;
    finalColor += vec3(0.0, 0.8, 1.0) * (0.02 / (r + 0.05)) * laserBeam;

    float alpha = clamp(max(max(finalColor.r, finalColor.g), finalColor.b), 0.0, 1.0);
    gl_FragColor = vec4(finalColor, alpha);
}
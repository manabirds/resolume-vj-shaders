/*{
  "DESCRIPTION": "Cyberpunk Hologram Ring & Laser Telemetry Scanner",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringCount", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 },
    { "NAME": "laserBeam", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glitchPulse", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;

    if (glitchPulse > 0.001) {
        float g = sin(st.y * 40.0 + t * 15.0) * 0.02 * glitchPulse;
        st.x += g;
    }

    float r = length(st);
    float a = atan(st.y, st.x);

    float rings = 0.0;
    float maxR = min(ringCount, 10.0);
    for (float i = 1.0; i <= 10.0; i++) {
        if (i > maxR) break;
        float radius = i * 0.045 + sin(t * 0.4 + i) * 0.008;
        float thickness = 0.0025 + 0.0008 * sin(t * 1.5 + i);
        float segDir = (mod(i, 2.0) == 0.0) ? 1.0 : -1.0;
        float segments = sin(a * (i + 2.0) + t * rotationSpeed * segDir * 1.5);
        float ringVal = smoothstep(thickness, 0.0, abs(r - radius));
        ringVal *= step(-0.2, segments);
        rings += ringVal;
    }

    float angleRot = mod(a - t * rotationSpeed * 2.0, 6.2831853);
    float scanRay = smoothstep(1.0, 0.0, angleRot) * laserBeam;
    scanRay *= smoothstep(0.48, 0.03, r);

    float crosshair = smoothstep(0.0015, 0.0, abs(st.x)) * step(r, 0.45) * 0.5
                    + smoothstep(0.0015, 0.0, abs(st.y)) * step(r, 0.45) * 0.5;
    float outerRing = smoothstep(0.003, 0.0, abs(r - 0.45)) * 0.8;

    float light = (rings + scanRay + crosshair + outerRing) * glowIntensity;

    vec3 baseColor = hsv2rgb(vec3(mod(0.52 + hueShift, 1.0), 0.85, 1.0));
    vec3 accentColor = hsv2rgb(vec3(mod(0.82 + hueShift, 1.0), 0.9, 1.0));
    vec3 finalColor = mix(baseColor, accentColor, scanRay * 0.7 + rings * 0.3) * light;

    finalColor *= smoothstep(0.5, 0.42, r);

    float luma = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)), 0.0, 1.0);
    gl_FragColor = vec4(finalColor, luma);
}
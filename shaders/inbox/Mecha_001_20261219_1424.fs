/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uCoreGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.14159 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float aud = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);

    // Outer toothed gear
    float teeth = floor(uGearTeeth);
    float gearShape = 0.38 + 0.025 * sign(sin(theta * teeth + loopT));
    float gearD = abs(r - gearShape) - 0.015;
    float gearMask = 1.0 - smoothstep(0.002, 0.01, gearD);

    // Inner counter-rotating turbine blades
    float turbineShape = 0.24 + 0.015 * sin(theta * (teeth * 0.5) - loopT * 1.5);
    float turbineD = abs(r - turbineShape) - 0.01;
    float turbineMask = 1.0 - smoothstep(0.002, 0.008, turbineD);

    // 2.5D SDF Normal illumination
    vec2 lightDir = vec2(cos(uLightAngle + loopT * 0.5), sin(uLightAngle + loopT * 0.5));
    float diff = max(dot(normalize(uv + 0.0001), lightDir), 0.0);
    vec3 mechaMetal = vec3(0.5, 0.6, 0.7) * (0.3 + 0.7 * diff);

    vec3 col = vec3(0.0);
    col += mechaMetal * (gearMask + turbineMask);

    // Plasma core flare & neon rings
    float ring1 = exp(-abs(r - 0.15) * 45.0) * (1.0 + aud * 1.5);
    float ring2 = exp(-abs(r - 0.32) * 55.0) * (1.0 + aud * 0.8);
    float corePlasma = exp(-r * 12.0) * uCoreGlow * (1.0 + aud * 2.0);

    col += vec3(0.0, 0.8, 1.0) * (ring1 + ring2);
    col += mix(vec3(0.1, 0.7, 1.0), vec3(1.0, 0.9, 0.6), corePlasma) * corePlasma;

    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

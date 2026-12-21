/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sci-Fi Mecha Reactor Core, Rotating Gears & Turbines",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uGearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uCoreGlow", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uAudioPulse", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    float pulseBoost = pow(clamp(uAudioPulse, 0.0, 1.0), 2.5) + audioMed * 0.5;

    // Outer toothed gear 1
    float teeth1 = sin((theta + loopT) * uGearTeeth);
    float gearR1 = 0.40 + 0.025 * smoothstep(-0.2, 0.2, teeth1);
    float gear1 = smoothstep(0.008, 0.0, abs(r - gearR1));

    // Counter-rotating inner gear 2
    float teeth2 = sin((theta - loopT * 1.5) * (uGearTeeth * 0.75));
    float gearR2 = 0.28 + 0.02 * smoothstep(-0.2, 0.2, teeth2);
    float gear2 = smoothstep(0.008, 0.0, abs(r - gearR2));

    // Turbine blades
    float blade = abs(sin(theta * 6.0 + loopT * 2.0));
    float turbine = smoothstep(0.08, 0.0, blade) * step(0.12, r) * step(r, 0.26);

    // Central plasma reactor core
    float core = 0.025 / (r + 0.015) * uCoreGlow * (1.0 + pulseBoost * 2.0);
    float ringReticle = smoothstep(0.006, 0.0, abs(r - 0.18));

    // 2.5D specular highlighting
    vec3 lightDir = normalize(vec3(cos(loopT), sin(loopT), 0.8));
    float spec = pow(max(dot(vec3(uv / (r + 0.001), 0.5), lightDir), 0.0), 16.0);

    vec3 col = vec3(0.0);
    col += vec3(0.0, 0.8, 1.0) * (gear1 + gear2) * (0.8 + spec * 0.7);
    col += vec3(1.0, 0.4, 0.1) * turbine * 1.4;
    col += vec3(0.2, 0.9, 1.0) * ringReticle * 1.2;
    col += vec3(0.9, 0.95, 1.0) * core * 0.8;

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

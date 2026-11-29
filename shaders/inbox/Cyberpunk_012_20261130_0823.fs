/*{
  "DESCRIPTION": "Cyberpunk Holographic HUD & Laser Scanner Grid for Layer 3 Overlays",
  "CREDIT": "Resolume VJ",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "laserIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "rotationSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "coreSize", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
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
    st += vec2(sin(st.y * 50.0 + t * 10.0), cos(st.x * 50.0 + t * 10.0)) * 0.005 * glitchPulse;
    float r = length(st);
    float a = atan(st.y, st.x);
    float radarAngle = mod(a - t * rotationSpeed * 2.0 + 3.14159265, 6.2831853) - 3.14159265;
    float radarBeam = smoothstep(0.5, 0.0, abs(radarAngle)) * exp(-3.0 * abs(radarAngle));
    float ringPattern = abs(sin(r * ringDensity * 3.14159265 - t));
    ringPattern = smoothstep(0.85, 0.98, ringPattern);
    float ticks = step(0.5, sin(a * 16.0 + floor(r * ringDensity)));
    ringPattern *= mix(0.4, 1.0, ticks);
    float core = smoothstep(0.01, 0.0, abs(r - coreSize * 0.5)) * 1.5;
    vec2 grid = abs(fract(st * 6.0 - 0.5) - 0.5);
    float gridLines = smoothstep(0.46, 0.5, max(grid.x, grid.y)) * smoothstep(0.5, 0.2, r);
    float intensity = (ringPattern + radarBeam * 1.5 + core + gridLines * 0.6) * laserIntensity;
    float baseHue = mod(hueShift + r * 0.3 + t * 0.05, 1.0);
    vec3 color = hsv2rgb(vec3(baseHue, 0.85, 1.0)) * intensity;
    color *= smoothstep(0.8, 0.3, r);
    float alpha = clamp(max(color.r, max(color.g, color.b)), 0.0, 1.0);
    gl_FragColor = vec4(color, alpha);
}
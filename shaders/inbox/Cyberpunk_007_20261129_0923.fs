/*{
  "DESCRIPTION": "Futuristic Cyberpunk Neon Grid & Hologram HUD Scanner",
  "CREDIT": "VJ Shader Specialist",
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Cyberpunk",
    "HUD",
    "Neon",
    "Tunnel"
  ],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.55,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "gridDensity",
      "TYPE": "float",
      "DEFAULT": 12.0,
      "MIN": 4.0,
      "MAX": 30.0
    },
    {
      "NAME": "ringRadius",
      "TYPE": "float",
      "DEFAULT": 0.45,
      "MIN": 0.1,
      "MAX": 0.9
    },
    {
      "NAME": "laserIntensity",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "warpFactor",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "pulseRate",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.1,
      "MAX": 4.0
    }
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

    // Space Warping
    vec2 uv = st;
    float r = length(uv);
    float angle = atan(uv.y, uv.x);
    uv += vec2(sin(uv.y * 8.0 + t), cos(uv.x * 8.0 + t)) * warpFactor * 0.03;

    // 1. Perspective Cyber Grid (Top & Bottom)
    float horizon = abs(uv.y) + 0.05;
    float z = 1.0 / horizon;
    vec2 gridUv = vec2(uv.x * z, z + t * 2.0);
    float gridX = smoothstep(0.06, 0.01, abs(fract(gridUv.x * (gridDensity * 0.08)) - 0.5));
    float gridY = smoothstep(0.06, 0.01, abs(fract(gridUv.y) - 0.5));
    float grid = (gridX + gridY) * smoothstep(0.0, 0.4, abs(uv.y)) * smoothstep(8.0, 0.0, z);

    // 2. Concentric Hologram HUD Rings
    float pulse = sin(t * pulseRate * 3.14159) * 0.03;
    float ringDist1 = abs(r - (ringRadius + pulse));
    float ringGlow1 = 0.003 / (ringDist1 + 0.001);
    
    float ringDist2 = abs(r - ringRadius * 0.6);
    float ringGlow2 = 0.002 / (ringDist2 + 0.001);

    // 3. Rotating HUD Radar Laser Sweep
    float sweepAngle = mod(angle - t * pulseRate * 1.5, 6.2831853);
    float radarSweep = smoothstep(0.8, 0.0, sweepAngle) * smoothstep(0.0, 0.6, r) * smoothstep(ringRadius + 0.2, 0.0, r);

    // 4. Digital Telemetry Ticks
    float ticks = step(0.82, sin(angle * 24.0)) * smoothstep(0.015, 0.0, abs(r - ringRadius * 0.8));

    // Colors & Composition
    vec3 primaryColor = hsv2rgb(vec3(hueShift, 0.9, 1.0));
    vec3 secondaryColor = hsv2rgb(vec3(fract(hueShift + 0.33), 0.85, 1.0));
    vec3 laserColor = hsv2rgb(vec3(fract(hueShift + 0.66), 0.8, 1.0));

    vec3 col = vec3(0.0);
    col += primaryColor * grid * 0.7;
    col += secondaryColor * (ringGlow1 + ringGlow2) * laserIntensity * 0.4;
    col += laserColor * radarSweep * laserIntensity * 0.8;
    col += primaryColor * ticks * 1.2;

    // Luminance output for Layer 4 Alpha Blending
    float alpha = clamp(max(max(col.r, col.g), col.b), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
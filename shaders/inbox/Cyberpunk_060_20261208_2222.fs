/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed 3D perspective neon hexagon gate tunnel for mainstage EDM visuals.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "gateDensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    },
    {
      "NAME": "twistAmount",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "pulseAmount",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.9, 1.0, 1.0]
    },
    {
      "NAME": "secondaryColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.0, 0.6, 1.0]
    }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHexagon(vec2 p, float r) {
  const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
  p = abs(p);
  p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
  p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
  return length(p) * sign(p.y);
}

void main() {
  vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
  
  // Audio & Beat reactivity
  float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
  float audioBoost = audioVolume * 0.5 + audioBass * 0.8;
  float totalPulse = 1.0 + (beat * 0.3 + audioBoost) * pulseAmount;
  
  // Perspective camera transformation
  float t = TIME * speed * 1.5;
  float z = 1.0 / (length(st) + 0.05);
  vec2 uv = st * z;
  
  // Twist & Angle math
  float angle = atan(uv.y, uv.x) + sin(z * 0.15 - t * 0.5) * twistAmount;
  float dist = length(uv);
  vec2 rotUV = vec2(cos(angle), sin(angle)) * dist;
  
  // Hexagonal tunnel coordinate space
  float tunnelZ = z * 0.4 / gateDensity + t * 2.0;
  float gateIndex = floor(tunnelZ);
  float gateFract = fract(tunnelZ);
  
  // Distance field calculation for neon edges
  vec2 hexUV = rotUV * (0.8 + 0.2 * sin(gateIndex * 1.5));
  float d = abs(sdHexagon(hexUV, 1.5 * totalPulse)) - 0.04;
  
  // Volumetric glow along Z-depth
  float depthFade = smoothstep(20.0, 2.0, z);
  float edgeGlow = 0.015 / (abs(d) + 0.008);
  edgeGlow *= smoothstep(0.9, 0.1, abs(gateFract - 0.5)); // Gate volumetric slices
  
  // Color interpolation between Primary & Secondary with HueShift
  float colorMix = sin(gateIndex * 0.7 + t + hueShift * 6.283) * 0.5 + 0.5;
  vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, colorMix);
  
  // Dynamic Hue shift modification
  baseCol = hsv2rgb(vec3(fract(hueShift + colorMix * 0.3), 0.9, 1.0));
  
  // Final color composition with core brightness
  vec3 finalColor = baseCol * edgeGlow * glowIntensity * depthFade;
  
  // Center laser ray flash
  float centerRay = 0.003 / (length(st) + 0.001);
  finalColor += mix(primaryColor.rgb, vec3(1.0), 0.5) * centerRay * (0.5 + beat * 0.5) * glowIntensity;
  
  // Tone mapping to avoid whiteout and keep rich deep contrast
  finalColor = finalColor / (1.0 + finalColor * 0.5);
  
  gl_FragColor = vec4(finalColor, 1.0);
}
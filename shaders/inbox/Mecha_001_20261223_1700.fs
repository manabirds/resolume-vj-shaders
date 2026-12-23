/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Sci-Fi Mecha & Reactor Core with 2.5D metallic normals.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uGearCount",
      "TYPE": "float",
      "DEFAULT": 8.0,
      "MIN": 4.0,
      "MAX": 16.0
    },
    {
      "NAME": "uCoreSize",
      "TYPE": "float",
      "DEFAULT": 0.35,
      "MIN": 0.1,
      "MAX": 0.8
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
#ifdef GL_ES
precision highp float;
#endif

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioB = pow(clamp(audioBass, 0.0, 1.0), 2.5) * uAudioBass;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    
    // Rotating gears & turbine blades
    float gearAngle = a * uGearCount + t;
    float gearTeeth = sin(gearAngle) * 0.5 + 0.5;
    float gearRing = smoothstep(0.4, 0.42, r) * smoothstep(0.55, 0.53, r);
    float gearPattern = gearRing * step(0.3, gearTeeth);
    
    // Core plasma
    float coreDist = abs(r - (uCoreSize + audioB * 0.1));
    float coreGlow = 0.015 / (coreDist + 0.005);
    float rays = sin(a * 12.0 - t * 2.0) * 0.5 + 0.5;
    
    vec3 colGear = vec3(0.0, 0.8, 1.0) * gearPattern * 1.5;
    vec3 colCore = vec3(0.1, 0.4, 1.0) * coreGlow + vec3(0.8, 0.9, 1.0) * coreGlow * rays;
    
    col += colGear + colCore;
    col *= uGlow;
    
    // Black floor clipping
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

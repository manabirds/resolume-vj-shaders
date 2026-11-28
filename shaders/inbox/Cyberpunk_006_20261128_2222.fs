/*
{
  "ISFVSN": "2.0",
  "TITLE": "Cyber Laser Grid",
  "DESCRIPTION": "High-tech holographic laser grid and HUD telemetry scanner for VJ overlay.",
  "CATEGORIES": ["Overlay", "Sci-Fi", "Laser", "HUD"],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "gridScale",
      "TYPE": "float",
      "DEFAULT": 5.0,
      "MIN": 1.0,
      "MAX": 15.0
    },
    {
      "NAME": "scanPos",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "laserWidth",
      "TYPE": "float",
      "DEFAULT": 0.05,
      "MIN": 0.01,
      "MAX": 0.2
    },
    {
      "NAME": "pulse",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "strobe",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}
*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = TIME * speed;
    
    // Perspective grid transformation
    vec2 pCoord = uv;
    pCoord.y += 0.3;
    float persp = abs(1.0 / (pCoord.y + 0.01));
    vec2 gridUV = vec2(pCoord.x * persp, t + persp);
    
    vec2 grid = abs(fract(gridUV * gridScale - 0.5) - 0.5) / fwidth(gridUV * gridScale);
    float line = min(grid.x, grid.y);
    float gridMask = 1.0 - min(line, 1.0);
    
    // Fade out distance and bottom black
    float horizonMask = smoothstep(-0.4, 0.1, uv.y);
    gridMask *= horizonMask * max(0.0, pCoord.y);
    
    // Laser pulse bar
    float scanLine = abs(uv.y - (scanPos * 2.0 - 1.0));
    float laser = smoothstep(laserWidth, 0.0, scanLine) * (0.8 + 0.2 * sin(t * 5.0));
    
    // Holographic radar ring
    float dist = length(uv);
    float ring = smoothstep(0.02, 0.0, abs(dist - (0.3 + 0.1 * sin(t)))) * step(dist, 0.4);
    
    float intensity = gridMask + laser * 1.5 + ring * 2.0;
    intensity *= (1.0 + strobe * 0.3 * sin(t * 20.0));
    intensity *= (0.7 + 0.3 * pulse);
    
    vec3 baseColor = hsv2rgb(vec3(hueShift + uv.x * 0.2 + t * 0.05, 0.8, 1.0));
    vec3 col = baseColor * intensity;
    
    float luma = clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
    gl_FragColor = vec4(col, luma);
}
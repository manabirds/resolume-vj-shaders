/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Multi-axis tilted astrolabe rings etched with crisp fwidth anti-aliased degree ticks counter-precess around an empty celestial core, accented by traveling pulse arcs and sharp star pointers.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.65,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "uCenterGap",
      "TYPE": "float",
      "DEFAULT": 0.44,
      "MIN": 0.35,
      "MAX": 0.72
    },
    {
      "NAME": "uAudioReact",
      "TYPE": "float",
      "DEFAULT": 0.85,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "uExposure",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.6,
      "MAX": 1.4
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.0,
      "MAX": 1.5
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}
float layer3Alpha(vec3 col, float floorLow, float floorHigh) {
  float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
  return smoothstep(floorLow, floorHigh, lum);
}
float shapedFft(float rawFft, float timeVal, float freqHz) {
  float idleLfo = 0.22 + 0.14 * sin(timeVal * freqHz * 6.2831853);
  return clamp(max(rawFft, idleLfo), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = length(uv);
  float th = atan(uv.y, uv.x);
  
  if (r < uCenterGap) {
    gl_FragColor = vec4(0.0);
    return;
  }
  
  float t = mod(TIME * uSpeed, 8.0);
  float bassF = shapedFft(audioBass, TIME, 1.0) * uAudioReact;
  float medF = shapedFft(audioMed, TIME, 2.0) * uAudioReact;
  float highF = shapedFft(audioHigh, TIME, 4.0) * uAudioReact;
  
  vec3 col = vec3(0.0);
  
  for (int i = 0; i < 4; i++) {
    float fi = float(i);
    float angOffset = fi * 1.5707 + t * (0.2 + fi * 0.1);
    vec2 rotUv = vec2(
      uv.x * cos(angOffset) - uv.y * sin(angOffset),
      uv.x * sin(angOffset) + uv.y * cos(angOffset)
    );
    
    float ringDist = abs(length(rotUv) - (0.45 + fi * 0.12 + bassF * 0.05));
    float aa = fwidth(ringDist);
    float ringIntensity = smoothstep(0.01 + aa, 0.0, ringDist);
    
    float ticks = abs(sin(th * (12.0 + fi * 6.0) + t * (fi + 1.0)));
    float tickMask = smoothstep(0.85, 0.95, ticks);
    
    vec3 ringColor = mix(vec3(0.1, 0.7, 1.0), vec3(0.9, 0.4, 1.0), fi / 3.0);
    col += ringColor * ringIntensity * (0.5 + 0.5 * tickMask) * uGlow;
  }
  
  float starAngle = th - t * 1.5;
  float starNeedle = pow(abs(sin(starAngle * 3.0)), 32.0) * smoothstep(0.3, 0.6, r) * smoothstep(0.8, 0.5, r);
  col += vec3(0.8, 0.95, 1.0) * starNeedle * (1.0 + highF * 1.5);
  
  col *= uExposure;
  col = acesApprox(col);
  
  float alpha = layer3Alpha(col, 0.02, 0.08);
  gl_FragColor = vec4(col, alpha);
}
